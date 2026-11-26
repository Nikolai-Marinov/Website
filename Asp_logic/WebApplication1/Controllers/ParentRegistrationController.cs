
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/account")]
[Authorize(Roles = "HealthcareProfessional,Admin")]
public class ParentRegistrationController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly AccountEmailConfirmationService _emailConfirmation;
    private readonly ILogger<ParentRegistrationController> _logger;

    public ParentRegistrationController(
        UserManager<IdentityUser> userManager,
        ApplicationDbContext context,
        AccountEmailConfirmationService emailConfirmation,
        ILogger<ParentRegistrationController> logger)
    {
        _userManager = userManager;
        _context = context;
        _emailConfirmation = emailConfirmation;
        _logger = logger;
    }

    [HttpPost("register-parent")]
    public async Task<IActionResult> RegisterParent(
        [FromBody] RegisterParentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ParentName) || request.ParentName.Trim().Length > 120)
            return BadRequest(new { message = "Parent name is required and must be 120 characters or fewer." });

        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Email and password are required."
            });
        }

        var email = request.Email.Trim();
        if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            return BadRequest(new { message = "Въведете валиден имейл адрес." });

        if (!_emailConfirmation.IsConfigured)
            return StatusCode(503, new { message = "Изпращането на имейли не е настроено. Профилът не беше създаден." });

        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(TranslateIdentityError)
            });
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Parent"
        );

        if (!roleResult.Succeeded)
        {
            // Remove the newly created account if role assignment fails.
            await _userManager.DeleteAsync(user);

            return StatusCode(500, new
            {
                message = "The account could not be assigned the Parent role."
            });
        }

        _context.ParentProfiles.Add(new ParentProfile
        {
            UserId = user.Id,
            DisplayName = request.ParentName.Trim()
        });
        await _context.SaveChangesAsync();

        try
        {
            await _emailConfirmation.SendConfirmationAsync(user, request.ParentName.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send the parent account confirmation email.");
            return StatusCode(503, new
            {
                message = "Профилът е създаден, но имейлът не беше изпратен. Родителят може да поиска нов от екрана за вход."
            });
        }

        return Ok(new
        {
            message = "Профилът е създаден. Изпратихме имейл с връзка за потвърждение."
        });
    }

    private static string TranslateIdentityError(IdentityError error) => error.Code switch
    {
        "PasswordTooShort" => "Паролата трябва да съдържа поне 8 символа.",
        "PasswordRequiresNonAlphanumeric" => "Паролата трябва да съдържа поне един специален знак.",
        "PasswordRequiresDigit" => "Паролата трябва да съдържа поне една цифра.",
        "PasswordRequiresLower" => "Паролата трябва да съдържа поне една малка буква.",
        "PasswordRequiresUpper" => "Паролата трябва да съдържа поне една главна буква.",
        "DuplicateEmail" or "DuplicateUserName" => "Вече има регистриран профил с този имейл адрес.",
        _ => error.Description
    };
}

public class RegisterParentRequest
{
    public string ParentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
