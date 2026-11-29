using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/treatment-reports")]
[Authorize(Roles = "Parent,HealthcareProfessional,Admin")]
public class TreatmentReportsController : ControllerBase
{
    private const long MaxFileSize = 20 * 1024 * 1024;
    private const int MaxFilesPerSave = 10;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov"
    };
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/gif", "image/webp",
        "video/mp4", "video/webm", "video/quicktime"
    };

    private readonly ApplicationDbContext _context;
    private readonly string _filesDirectory;
    private readonly CloudinaryMediaStorage _mediaStorage;

    public TreatmentReportsController(ApplicationDbContext context, IWebHostEnvironment environment, CloudinaryMediaStorage mediaStorage)
    {
        _context = context;
        _filesDirectory = Path.Combine(environment.ContentRootPath, "uploads", "treatment-files");
        _mediaStorage = mediaStorage;
    }

    [HttpGet("{babyId:int}")]
    public async Task<IActionResult> GetHistory(int babyId)
    {
        if (!await CanViewBaby(babyId))
            return NotFound();

        var reports = await _context.TreatmentReports
            .AsNoTracking()
            .Where(report => report.BabyId == babyId)
            .OrderByDescending(report => report.RecordedAt)
            .ToListAsync();

        var groups = reports
            .GroupBy(report => report.RecordedAt)
            .OrderByDescending(group => group.Key)
            .ToList();

        var versions = groups.Select((group, index) => new
            {
                versionNumber = groups.Count - index,
                versionId = group.Min(report => report.TreatmentReportId),
                savedAt = group.Key,
                treatmentCount = group.Count()
            });

        return Ok(versions);
    }

    [HttpGet("versions/{versionId:int}")]
    public async Task<IActionResult> GetVersion(int versionId)
    {
        var reference = await _context.TreatmentReports
            .AsNoTracking()
            .FirstOrDefaultAsync(report => report.TreatmentReportId == versionId);

        if (reference is null || !await CanViewBaby(reference.BabyId))
            return NotFound();

        var reports = await _context.TreatmentReports
            .AsNoTracking()
            .Where(report => report.BabyId == reference.BabyId && report.RecordedAt == reference.RecordedAt)
            .Include(report => report.Baby)
            .Include(report => report.Treatment)
                .ThenInclude(treatment => treatment!.TreatmentType)
            .Include(report => report.Answers)
                .ThenInclude(answer => answer.Question)
            .Include(report => report.Files)
            .OrderBy(report => report.Treatment!.DisplayOrder)
            .ToListAsync();

        var versionNumber = await _context.TreatmentReports
            .Where(report => report.BabyId == reference.BabyId)
            .Select(report => report.RecordedAt)
            .Distinct()
            .CountAsync(savedAt => savedAt <= reference.RecordedAt);

        return Ok(new
        {
            versionId,
            versionNumber,
            savedAt = reference.RecordedAt,
            babyId = reference.BabyId,
            babyName = reports.FirstOrDefault()?.Baby?.Name,
            treatments = reports.Select(report => new
            {
                report.TreatmentId,
                treatmentName = report.Treatment?.Name,
                treatmentTypeName = report.Treatment?.TreatmentType?.Name,
                answers = report.Answers.Select(answer => new
                {
                    answer.QuestionId,
                    questionText = answer.Question?.QuestionText,
                    answer.AnswerValue
                }),
                files = report.Files.Select(file => new
                {
                    file.FileId,
                    file.FileName,
                    file.ContentType,
                    file.FileSize
                })
            })
        });
    }

    [HttpPost]
    [RequestSizeLimit(220_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 220_000_000)]
    public async Task<IActionResult> SaveTreatments(
        [FromForm] SaveTreatmentReportsRequest request)
    {
        if (!await CanSaveTreatments(request.BabyId))
            return NotFound();

        if (request.Treatments is null || request.Treatments.Count == 0)
            return BadRequest(new { message = "Изберете поне едно лечение." });

        if (request.Treatments.Any(item => item.TreatmentId <= 0) ||
            request.Treatments.Select(item => item.TreatmentId).Distinct().Count() != request.Treatments.Count)
        {
            return BadRequest(new { message = "Избраният списък с лечения е невалиден." });
        }

        var totalFiles = 0;
        foreach (var submitted in request.Treatments)
        {
            submitted.Files ??= new List<IFormFile>();
            totalFiles += submitted.Files.Count;
            if (submitted.Files.Count > MaxFilesPerSave)
                return BadRequest(new { message = "Можете да прикачите до 10 файла към всяко лечение." });

            for (var index = 0; index < submitted.Files.Count; index++)
            {
                var file = submitted.Files[index];
                var extension = Path.GetExtension(Path.GetFileName(file.FileName));
                if (file.Length <= 0 || file.Length > MaxFileSize ||
                    !AllowedExtensions.Contains(extension) ||
                    !AllowedContentTypes.Contains(file.ContentType))
                {
                    return BadRequest(new { message = "Качвайте снимки или видеоклипове във формат JPG, PNG, WEBP, GIF, MP4, WEBM или MOV до 20 MB за файл." });
                }
            }
        }

        if (totalFiles > MaxFilesPerSave)
            return BadRequest(new { message = "Можете да прикачите общо до 10 файла към един отчет." });
        if (totalFiles > 0 && !_mediaStorage.IsConfigured)
            return StatusCode(503, new { message = "Cloudinary не е настроен. Качването на файлове ще бъде налично след конфигурирането му." });

        var treatmentIds = request.Treatments.Select(item => item.TreatmentId).ToArray();
        var treatments = await _context.Treatments
            .Where(treatment => treatmentIds.Contains(treatment.TreatmentId) && treatment.IsActive)
            .ToListAsync();

        if (treatments.Count != treatmentIds.Length)
            return BadRequest(new { message = "Едно или повече избрани лечения не са валидни." });

        var questions = await _context.TreatmentQuestions.AsNoTracking().ToListAsync();
        var treatmentsById = treatments.ToDictionary(item => item.TreatmentId);
        foreach (var submitted in request.Treatments)
        {
            var treatment = treatmentsById[submitted.TreatmentId];
            var answers = submitted.Answers ?? new List<SaveTreatmentAnswer>();

            if (answers.Select(answer => answer.QuestionId).Distinct().Count() != answers.Count)
                return BadRequest(new { message = "Има повторени отговори." });

            foreach (var answer in answers)
            {
                var question = questions.FirstOrDefault(item =>
                    item.QuestionId == answer.QuestionId &&
                    (item.TreatmentTypeId is null || item.TreatmentTypeId == treatment.TreatmentTypeId));

                if (question is null)
                    return BadRequest(new { message = "Въпросът не принадлежи към избраното лечение." });

                if (question.IsRequired && string.IsNullOrWhiteSpace(answer.AnswerValue))
                    return BadRequest(new { message = $"Моля, попълнете: {question.QuestionText}" });

                if (!QuestionChoiceCatalog.IsValidAnswer(
                    question.QuestionId, true, question.AnswerType, question.Options, answer.AnswerValue))
                {
                    return BadRequest(new { message = $"Изберете валиден отговор за: {question.QuestionText}" });
                }
            }

            var submittedQuestionIds = answers.Select(answer => answer.QuestionId).ToHashSet();
            var missingRequiredQuestion = questions.Any(question =>
                question.IsRequired &&
                (question.TreatmentTypeId is null || question.TreatmentTypeId == treatment.TreatmentTypeId) &&
                !IsMediaQuestion(question) &&
                !submittedQuestionIds.Contains(question.QuestionId));

            var missingRequiredFile = questions.Any(question =>
                question.IsRequired && IsMediaQuestion(question) &&
                (question.TreatmentTypeId is null || question.TreatmentTypeId == treatment.TreatmentTypeId) &&
                submitted.Files.Count == 0);

            if (missingRequiredQuestion || missingRequiredFile)
                return BadRequest(new { message = "Попълнете всички задължителни полета и прикачете необходимите файлове." });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var recordedAt = DateTime.UtcNow;
            var newReports = new List<TreatmentReport>();

            foreach (var submitted in request.Treatments)
            {
                var report = new TreatmentReport
                {
                    BabyId = request.BabyId,
                    TreatmentId = submitted.TreatmentId,
                    RecordedAt = recordedAt,
                    Answers = (submitted.Answers ?? new List<SaveTreatmentAnswer>()).Select(answer => new TreatmentAnswer
                    {
                        QuestionId = answer.QuestionId,
                        AnswerValue = answer.AnswerValue
                    }).ToList()
                };

                for (var index = 0; index < submitted.Files.Count; index++)
                {
                    var file = submitted.Files[index];
                    var cloudAsset = await _mediaStorage.UploadAsync(file, "treatments");

                    report.Files.Add(new TreatmentReportFile
                    {
                        FileName = Path.GetFileName(file.FileName),
                        StoredFileName = "",
                        StorageUrl = cloudAsset.SecureUrl,
                        StoragePublicId = cloudAsset.PublicId,
                        ContentType = file.ContentType,
                        FileSize = file.Length,
                        UploadedAt = recordedAt
                    });
                }

                _context.TreatmentReports.Add(report);
                newReports.Add(report);
            }

            if (User.IsInRole("HealthcareProfessional"))
            {
                var professionalId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var professionalEmail = await _context.Users
                    .Where(user => user.Id == professionalId)
                    .Select(user => user.Email)
                    .FirstOrDefaultAsync();
                var selectedTreatmentNames = request.Treatments
                    .Select(item => treatmentsById[item.TreatmentId].Name)
                    .Distinct()
                    .ToList();
                var child = await _context.Babies.FirstAsync(item => item.BabyId == request.BabyId);
                var notificationMessage = $"Медицинско лице {professionalEmail ?? "от вашия медицински екип"} добави препоръка за лечение за {child.Name}: {string.Join(", ", selectedTreatmentNames)}.";
                if (notificationMessage.Length > 500)
                {
                    notificationMessage = notificationMessage[..497] + "...";
                }

                _context.ParentNotifications.Add(new ParentNotification
                {
                    ParentId = child.ParentId,
                    BabyId = child.BabyId,
                    HealthcareProfessionalId = professionalId,
                    Message = notificationMessage,
                    CreatedAt = recordedAt
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Информацията за лечението е запазена.",
                versionId = newReports.Min(report => report.TreatmentReportId),
                savedAt = recordedAt
            });
        }
        catch
        {
            throw;
        }
    }

    [HttpGet("files/{fileId:int}")]
    public async Task<IActionResult> GetFile(int fileId)
    {
        var file = await _context.TreatmentReportFiles
            .AsNoTracking()
            .Include(item => item.TreatmentReport)
            .FirstOrDefaultAsync(item => item.FileId == fileId);

        if (file?.TreatmentReport is null || !await CanViewBaby(file.TreatmentReport.BabyId))
            return NotFound();

        if (!string.IsNullOrWhiteSpace(file.StorageUrl) && !string.IsNullOrWhiteSpace(file.StoragePublicId))
        {
            var cloudBytes = await _mediaStorage.DownloadAsync(file.StoragePublicId, file.StorageUrl, file.ContentType);
            return File(cloudBytes, file.ContentType, enableRangeProcessing: false);
        }

        var path = Path.Combine(_filesDirectory, file.StoredFileName);
        if (!System.IO.File.Exists(path))
            return NotFound();

        return PhysicalFile(path, file.ContentType, enableRangeProcessing: true);
    }

    private async Task<bool> OwnsBaby(int babyId)
    {
        if (User.IsInRole("Admin")) return true;
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(parentId) && await _context.Babies.AnyAsync(baby =>
            baby.BabyId == babyId && baby.ParentId == parentId);
    }

    private async Task<bool> CanSaveTreatments(int babyId)
    {
        var baby = await _context.Babies.AsNoTracking().FirstOrDefaultAsync(item => item.BabyId == babyId);
        if (baby is null) return false;
        if (User.IsInRole("Admin")) return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return false;
        if (User.IsInRole("Parent")) return baby.ParentId == userId;
        if (!User.IsInRole("HealthcareProfessional")) return false;

        return await _context.HealthcareAccessGrants.AnyAsync(grant =>
            grant.ParentId == baby.ParentId && grant.HealthcareProfessionalId == userId);
    }

    private async Task<bool> CanViewBaby(int babyId)
    {
        if (await OwnsBaby(babyId)) return true;
        if (!User.IsInRole("HealthcareProfessional")) return false;
        var professionalId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(professionalId)) return false;
        return await _context.HealthcareAccessGrants.AnyAsync(grant =>
            grant.HealthcareProfessionalId == professionalId &&
            _context.Babies.Any(baby => baby.BabyId == babyId && baby.ParentId == grant.ParentId));
    }

    private static bool IsMediaQuestion(TreatmentQuestion question)
    {
        if (question.AnswerType == "file")
            return true;

        return new[] { "сним", "фот", "виде", "клип", "photo", "video", "image" }
            .Any(term => question.QuestionText.Contains(term, StringComparison.OrdinalIgnoreCase));
    }
}

public class SaveTreatmentReportsRequest
{
    public int BabyId { get; set; }
    public List<SaveTreatmentReportItem> Treatments { get; set; } = new();
}

public class SaveTreatmentReportItem
{
    public int TreatmentId { get; set; }
    public List<SaveTreatmentAnswer> Answers { get; set; } = new();
    public List<IFormFile> Files { get; set; } = new();
}

public class SaveTreatmentAnswer
{
    public int QuestionId { get; set; }
    public string? AnswerValue { get; set; }
}

