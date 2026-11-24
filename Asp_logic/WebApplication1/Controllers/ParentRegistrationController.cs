
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/account")]
[Authorize(Roles = "HealthcareProfessional,Admin")]
public class ParentRegistrationController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public ParentRegistrationController(
        UserManager<IdentityUser> userManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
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

        var user = new IdentityUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim()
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

        return Ok(new
        {
            message = "Родителският профил е създаден успешно."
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
