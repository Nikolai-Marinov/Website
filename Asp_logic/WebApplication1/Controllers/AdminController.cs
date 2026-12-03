using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(
    UserManager<IdentityUser> userManager,
    ApplicationDbContext db,
    AccountEmailConfirmationService emailConfirmation,
    ILogger<AdminController> logger) : ControllerBase
{
    private static readonly string[] AllowedRoles = ["Parent", "HealthcareProfessional", "Admin"];

    [HttpGet("overview")]
    public async Task<IActionResult> Overview()
    {
        var parents = await userManager.GetUsersInRoleAsync("Parent");
        var professionals = await userManager.GetUsersInRoleAsync("HealthcareProfessional");
        var admins = await userManager.GetUsersInRoleAsync("Admin");
        return Ok(new
        {
            users = await userManager.Users.CountAsync(),
            parents = parents.Count,
            healthcareProfessionals = professionals.Count,
            administrators = admins.Count,
            children = await db.Babies.CountAsync(),
            symptomReports = await db.SymptomReports.CountAsync(),
            treatmentReports = await db.TreatmentReports.CountAsync()
        });
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users()
    {
        var users = await userManager.Users.AsNoTracking().OrderBy(user => user.Email).ToListAsync();
        var displayNames = await db.ParentProfiles.AsNoTracking().ToDictionaryAsync(profile => profile.UserId, profile => profile.DisplayName);
        var result = new List<object>();
        foreach (var user in users)
            result.Add(new { userId = user.Id, email = user.Email, emailConfirmed = user.EmailConfirmed, isEnabled = user.LockoutEnd != DateTimeOffset.MaxValue, displayName = displayNames.GetValueOrDefault(user.Id), roles = await userManager.GetRolesAsync(user) });
        return Ok(result);
    }

    [HttpPut("parents/{parentId}/status")]
    public async Task<IActionResult> SetParentStatus(string parentId, [FromBody] SetParentStatusRequest request)
    {
        var parent = await userManager.FindByIdAsync(parentId);
        if (parent is null || !await userManager.IsInRoleAsync(parent, "Parent")) return NotFound();

        var lockoutEnabled = await userManager.SetLockoutEnabledAsync(parent, true);
        if (!lockoutEnabled.Succeeded) return BadRequest(new { errors = lockoutEnabled.Errors.Select(error => error.Description) });

        var lockoutEnd = await userManager.SetLockoutEndDateAsync(parent, request.Enabled ? null : DateTimeOffset.MaxValue);
        if (!lockoutEnd.Succeeded) return BadRequest(new { errors = lockoutEnd.Errors.Select(error => error.Description) });

        if (request.Enabled)
            await userManager.ResetAccessFailedCountAsync(parent);

        return Ok(new { parentId = parent.Id, enabled = request.Enabled });
    }

    [HttpPost("healthcare-professionals")]
    public async Task<IActionResult> CreateHealthcareProfessional([FromBody] CreateHealthcareProfessionalRequest request)
    {
        var email = request.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Имейлът и паролата са задължителни." });

        if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            return BadRequest(new { message = "Въведете валиден имейл адрес." });

        if (!emailConfirmation.IsConfigured)
            return StatusCode(503, new { message = "Изпращането на имейли не е настроено. Профилът не беше създаден." });

        if (await userManager.FindByEmailAsync(email) is not null)
            return BadRequest(new { message = "Вече има регистриран профил с този имейл адрес." });

        var user = new IdentityUser { UserName = email, Email = email };
        var created = await userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded) return BadRequest(new { errors = created.Errors.Select(TranslateIdentityError) });

        var roleResult = await userManager.AddToRoleAsync(user, "HealthcareProfessional");
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return StatusCode(500, new { message = "Ролята на медицинско лице не можа да бъде зададена." });
        }

        try
        {
            await emailConfirmation.SendConfirmationAsync(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send the medical account confirmation email.");
            return StatusCode(503, new { message = "Профилът е създаден, но имейлът не беше изпратен. Изпратете потвърждение от екрана за вход." });
        }

        return Ok(new { userId = user.Id, email = user.Email, role = "HealthcareProfessional", message = "Профилът е създаден. Изпратихме имейл с връзка за потвърждение." });
    }

    [HttpPost("parents/{parentId}/password-reset")]
    public async Task<IActionResult> SendParentPasswordReset(string parentId)
    {
        var parent = await userManager.FindByIdAsync(parentId);
        if (parent is null || !await userManager.IsInRoleAsync(parent, "Parent")) return NotFound();
        if (!parent.EmailConfirmed) return BadRequest(new { message = "Родителят трябва първо да потвърди имейла си." });
        if (!emailConfirmation.IsConfigured) return StatusCode(503, new { message = "Изпращането на имейли не е настроено." });

        try
        {
            await emailConfirmation.SendPasswordSetupAsync(parent);
            return Ok(new { message = "Изпратихме на родителя защитена връзка за смяна на паролата." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send a parent password reset link from admin panel.");
            return StatusCode(503, new { message = "Имейлът за смяна на паролата не можа да бъде изпратен." });
        }
    }

    private static string TranslateIdentityError(IdentityError error) => error.Code switch
    {
        "PasswordTooShort" => "Паролата трябва да съдържа поне 8 символа.",
        "PasswordRequiresNonAlphanumeric" => "Паролата трябва да съдържа поне един специален символ (например ! или #).",
        "PasswordRequiresDigit" => "Паролата трябва да съдържа поне една цифра.",
        "PasswordRequiresLower" => "Паролата трябва да съдържа поне една малка буква.",
        "PasswordRequiresUpper" => "Паролата трябва да съдържа поне една главна буква.",
        "DuplicateEmail" or "DuplicateUserName" => "Вече има регистриран профил с този имейл адрес.",
        _ => error.Description
    };

    [HttpPut("users/{userId}/role")]
    public async Task<IActionResult> SetRole(string userId, [FromBody] SetUserRoleRequest request)
    {
        if (!AllowedRoles.Contains(request.Role)) return BadRequest(new { message = "Невалидна роля." });
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Contains("Admin") && request.Role != "Admin")
        {
            var adminCount = (await userManager.GetUsersInRoleAsync("Admin")).Count;
            if (adminCount <= 1) return BadRequest(new { message = "Не може да бъде премахната ролята на последния администратор." });
            if (user.Id == userManager.GetUserId(User)) return BadRequest(new { message = "Не можете да премахнете собствената си администраторска роля." });
        }

        var removed = await userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removed.Succeeded) return BadRequest(new { errors = removed.Errors.Select(error => error.Description) });
        var added = await userManager.AddToRoleAsync(user, request.Role);
        if (!added.Succeeded) return BadRequest(new { errors = added.Errors.Select(error => error.Description) });
        return Ok(new { userId = user.Id, email = user.Email, roles = await userManager.GetRolesAsync(user) });
    }

    [HttpGet("patients")]
    public async Task<IActionResult> AllPatients()
    {
        var children = await db.Babies.AsNoTracking().Include(baby => baby.Parent)
            .OrderBy(baby => baby.Name)
            .Select(baby => new
            {
                baby.BabyId,
                baby.Name,
                baby.BirthDate,
                baby.Gender,
                ParentEmail = baby.Parent!.Email,
                ParentName = db.ParentProfiles.Where(profile => profile.UserId == baby.ParentId).Select(profile => profile.DisplayName).FirstOrDefault() ?? baby.Parent.Email
            })
            .ToListAsync();
        return Ok(children);
    }

    [HttpGet("healthcare-access")]
    public async Task<IActionResult> HealthcareAccess()
    {
        var grants = await db.HealthcareAccessGrants.AsNoTracking()
            .Include(grant => grant.Parent)
            .Include(grant => grant.HealthcareProfessional)
            .OrderBy(grant => grant.Parent!.Email)
            .Select(grant => new
            {
                grant.GrantId,
                parentId = grant.ParentId,
                parentEmail = grant.Parent!.Email,
                parentName = db.ParentProfiles
                    .Where(profile => profile.UserId == grant.ParentId)
                    .Select(profile => profile.DisplayName)
                    .FirstOrDefault() ?? grant.Parent.Email,
                healthcareProfessionalEmail = grant.HealthcareProfessional!.Email,
                grant.GrantedAt
            })
            .ToListAsync();

        return Ok(grants);
    }

    [HttpDelete("healthcare-access/{grantId:int}")]
    public async Task<IActionResult> RevokeHealthcareAccess(int grantId)
    {
        var grant = await db.HealthcareAccessGrants
            .FirstOrDefaultAsync(item => item.GrantId == grantId);
        if (grant is null) return NotFound();

        db.HealthcareAccessGrants.Remove(grant);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

public class CreateHealthcareProfessionalRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }
public class SetUserRoleRequest { public string Role { get; set; } = ""; }
public class SetParentStatusRequest { public bool Enabled { get; set; } }
