using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _db;
    private readonly AccountEmailConfirmationService _emailConfirmation;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<IdentityUser> userManager,
        ApplicationDbContext db,
        AccountEmailConfirmationService emailConfirmation,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _db = db;
        _emailConfirmation = emailConfirmation;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Code))
            return BadRequest(new { message = "Връзката за потвърждение е непълна." });

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user is null) return BadRequest(new { message = "Връзката е невалидна или е изтекла." });
        if (user.EmailConfirmed) return Ok(new { message = "Имейл адресът вече е потвърден." });

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Code));
        }
        catch (FormatException)
        {
            return BadRequest(new { message = "Връзката е невалидна или е изтекла." });
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
            return BadRequest(new { message = "Връзката е невалидна или е изтекла. Изпратете нов имейл за потвърждение." });

        return Ok(new { message = "Имейл адресът е потвърден. Вече можете да влезете в профила си." });
    }

    [AllowAnonymous]
    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationRequest request)
    {
        const string genericMessage = "Ако има непотвърден профил с този адрес, ще бъде изпратен нов имейл за потвърждение.";
        var email = request.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            return Ok(new { message = genericMessage });

        if (!_emailConfirmation.IsConfigured)
            return StatusCode(503, new { message = "Изпращането на имейли все още не е настроено." });

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || user.EmailConfirmed) return Ok(new { message = genericMessage });

        try
        {
            var displayName = await _db.ParentProfiles
                .Where(profile => profile.UserId == user.Id)
                .Select(profile => profile.DisplayName)
                .FirstOrDefaultAsync();
            await _emailConfirmation.SendConfirmationAsync(user, displayName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resend an account confirmation email.");
            return StatusCode(503, new { message = "Имейлът не можа да бъде изпратен. Опитайте отново по-късно." });
        }

        return Ok(new { message = genericMessage });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = id is null ? null : await _userManager.FindByIdAsync(id);
        if (user is null) return Unauthorized();

        return Ok(new
        {
            userId = user.Id,
            email = user.Email,
            displayName = await _db.ParentProfiles.Where(profile => profile.UserId == user.Id).Select(profile => profile.DisplayName).FirstOrDefaultAsync(),
            roles = await _userManager.GetRolesAsync(user)
        });
    }

    [HttpPut("profile")]
    [Authorize(Roles = "Parent,Admin,HealthcareProfessional")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateParentProfileRequest request)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var name = request.DisplayName?.Trim();
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) || name.Length > 120)
            return BadRequest(new { message = "Въведете име до 120 символа." });

        var profile = await _db.ParentProfiles.FirstOrDefaultAsync(item => item.UserId == id);
        if (profile is null)
            _db.ParentProfiles.Add(new WebApplication1.Models.ParentProfile { UserId = id, DisplayName = name });
        else profile.DisplayName = name;
        await _db.SaveChangesAsync();
        return Ok(new { displayName = name });
    }
}

public class UpdateParentProfileRequest { public string? DisplayName { get; set; } }
public class ConfirmEmailRequest { public string? UserId { get; set; } public string? Code { get; set; } }
public class ResendConfirmationRequest { public string? Email { get; set; } }
