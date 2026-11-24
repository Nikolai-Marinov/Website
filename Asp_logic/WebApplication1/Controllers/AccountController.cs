using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _db;

    public AccountController(UserManager<IdentityUser> userManager, ApplicationDbContext db)
    {
        _userManager = userManager;
        _db = db;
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
