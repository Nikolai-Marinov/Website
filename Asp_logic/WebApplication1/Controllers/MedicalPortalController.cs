using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/medical-portal")]
[Authorize(Roles = "HealthcareProfessional")]
public class MedicalPortalController(
    ApplicationDbContext db,
    UserManager<IdentityUser> userManager,
    AccountEmailConfirmationService emailConfirmation,
    ILogger<MedicalPortalController> logger) : ControllerBase
{
    [HttpGet("parents")]
    public async Task<IActionResult> Parents()
    {
        var professionalId = CurrentUserId();
        if (professionalId is null) return Unauthorized();

        var parentIds = await db.HealthcareAccessGrants.AsNoTracking()
            .Where(grant => grant.HealthcareProfessionalId == professionalId)
            .Select(grant => grant.ParentId).Distinct().ToListAsync();

        var parents = await (from user in db.Users.AsNoTracking()
                             where parentIds.Contains(user.Id)
                             join profile in db.ParentProfiles.AsNoTracking() on user.Id equals profile.UserId into profiles
                             from profile in profiles.DefaultIfEmpty()
                             orderby profile != null ? profile.DisplayName : user.Email
                             select new { parentId = user.Id, parentName = profile == null ? user.Email : profile.DisplayName, email = user.Email, emailConfirmed = user.EmailConfirmed, isEnabled = user.LockoutEnd != DateTimeOffset.MaxValue })
            .ToListAsync();

        var result = new List<object>();
        foreach (var parent in parents)
        {
            var count = await db.Babies.CountAsync(baby => baby.ParentId == parent.parentId);
            result.Add(new { parent.parentId, parent.parentName, parent.email, parent.emailConfirmed, parent.isEnabled, childrenCount = count });
        }
        return Ok(result);
    }

    [HttpPut("parents/{parentId}/status")]
    public async Task<IActionResult> SetParentStatus(string parentId, [FromBody] MedicalSetParentStatusRequest request)
    {
        var professionalId = CurrentUserId();
        if (professionalId is null || !await HasParentAccess(parentId, professionalId)) return NotFound();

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

    [HttpGet("parents/{parentId}/children")]
    public async Task<IActionResult> Children(string parentId)
    {
        var professionalId = CurrentUserId();
        if (professionalId is null || !await HasParentAccess(parentId, professionalId)) return NotFound();

        var children = await db.Babies.AsNoTracking()
            .Where(baby => baby.ParentId == parentId)
            .OrderBy(baby => baby.Name)
            .Select(baby => new { baby.BabyId, baby.Name, baby.BirthDate, baby.Gender })
            .ToListAsync();
        return Ok(children);
    }

    [HttpPost("parents/{parentId}/password-reset")]
    public async Task<IActionResult> SendParentPasswordReset(string parentId)
    {
        var professionalId = CurrentUserId();
        if (professionalId is null || !await HasParentAccess(parentId, professionalId)) return NotFound();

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
            logger.LogError(ex, "Failed to send a parent password reset link from medical portal.");
            return StatusCode(503, new { message = "Имейлът за смяна на паролата не можа да бъде изпратен." });
        }
    }

    [HttpGet("children/{babyId:int}")]
    public async Task<IActionResult> ChildDetails(int babyId)
    {
        var professionalId = CurrentUserId();
        if (professionalId is null) return Unauthorized();
        var baby = await db.Babies.AsNoTracking().Include(item => item.Parent)
            .FirstOrDefaultAsync(item => item.BabyId == babyId);
        if (baby is null || !await HasParentAccess(baby.ParentId, professionalId)) return NotFound();

        var parentProfile = await db.ParentProfiles.AsNoTracking()
            .FirstOrDefaultAsync(profile => profile.UserId == baby.ParentId);
        var version = await db.SymptomReportVersions.AsNoTracking()
            .Where(item => item.Report!.BabyId == babyId)
            .Include(item => item.Report)
            .Include(item => item.Symptoms).ThenInclude(symptom => symptom.SymptomType)
            .Include(item => item.Symptoms).ThenInclude(symptom => symptom.Answers).ThenInclude(answer => answer.Question)
            .Include(item => item.Symptoms).ThenInclude(symptom => symptom.Files)
            .OrderByDescending(item => item.SavedAt)
            .FirstOrDefaultAsync();

        var treatments = await db.TreatmentReports.AsNoTracking()
            .Where(report => report.BabyId == babyId)
            .Include(report => report.Treatment).ThenInclude(treatment => treatment!.TreatmentType)
            .Include(report => report.Answers).ThenInclude(answer => answer.Question)
            .OrderByDescending(report => report.RecordedAt)
            .Take(25)
            .ToListAsync();

        return Ok(new
        {
            baby.BabyId,
            baby.Name,
            baby.BirthDate,
            baby.Gender,
            parentName = parentProfile?.DisplayName ?? baby.Parent?.Email,
            parentEmail = baby.Parent?.Email,
            latestSymptomReport = version is null ? null : new
            {
                reportDate = version.Report?.ReportDate,
                versionNumber = version.VersionNumber,
                savedAt = version.SavedAt,
                symptoms = version.Symptoms.Select(symptom => new
                {
                    symptomName = symptom.SymptomType?.Name,
                    answers = symptom.Answers.Select(answer => new { question = answer.Question?.QuestionText, value = answer.AnswerValue }),
                    files = symptom.Files.Select(file => new { file.FileId, file.FileName, file.ContentType })
                })
            },
            treatments = treatments.Select(report => new
            {
                treatment = report.Treatment?.Name,
                category = report.Treatment?.TreatmentType?.Name,
                recordedAt = report.RecordedAt,
                answers = report.Answers.Select(answer => new { question = answer.Question?.QuestionText, value = answer.AnswerValue })
            })
        });
    }

    [HttpGet("food-diary-requests/{babyId:int}")]
    public async Task<IActionResult> FoodDiaryRequests(int babyId)
    {
        var professionalId = CurrentUserId();
        var baby = await db.Babies.AsNoTracking().FirstOrDefaultAsync(item => item.BabyId == babyId);
        if (professionalId is null || baby is null || !await HasParentAccess(baby.ParentId, professionalId)) return NotFound();

        var requests = await db.FoodDiaryRequests.AsNoTracking()
            .Where(request => request.BabyId == babyId && request.HealthcareProfessionalId == professionalId)
            .OrderByDescending(request => request.RequestedAt)
            .Select(request => new { request.RequestId, request.RequestedDate, request.Message, request.Status, request.RequestedAt, request.CompletedAt })
            .ToListAsync();
        return Ok(requests);
    }

    [HttpPost("food-diary-requests")]
    public async Task<IActionResult> RequestFoodDiary([FromBody] CreateFoodDiaryRequest request)
    {
        var professionalId = CurrentUserId();
        var baby = await db.Babies.FirstOrDefaultAsync(item => item.BabyId == request.BabyId);
        if (professionalId is null || baby is null || !await HasParentAccess(baby.ParentId, professionalId)) return NotFound();
        if (request.RequestedDate == default || request.RequestedDate > GetSofiaDate())
            return BadRequest(new { message = "Изберете днешна или минала дата." });

        var diaryRequest = new FoodDiaryRequest
        {
            BabyId = baby.BabyId,
            ParentId = baby.ParentId,
            HealthcareProfessionalId = professionalId,
            RequestedDate = request.RequestedDate,
            Message = string.IsNullOrWhiteSpace(request.Message) ? null : request.Message.Trim(),
            RequestedAt = DateTime.UtcNow
        };
        db.FoodDiaryRequests.Add(diaryRequest);
        await db.SaveChangesAsync();
        return Ok(new { requestId = diaryRequest.RequestId, message = "Заявката за хранителен дневник е изпратена до родителя." });
    }

    private string? CurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private Task<bool> HasParentAccess(string parentId, string professionalId) =>
        db.HealthcareAccessGrants.AnyAsync(grant => grant.ParentId == parentId && grant.HealthcareProfessionalId == professionalId);

    private static DateOnly GetSofiaDate()
    {
        var timezone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timezone));
    }
}

public class CreateFoodDiaryRequest
{
    public int BabyId { get; set; }
    public DateOnly RequestedDate { get; set; }
    public string? Message { get; set; }
}

public class MedicalSetParentStatusRequest
{
    public bool Enabled { get; set; }
}
