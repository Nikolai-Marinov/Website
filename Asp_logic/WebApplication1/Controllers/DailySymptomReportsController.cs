
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/daily-symptom-reports")]
[Authorize]
public class DailySymptomReportsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly CloudinaryMediaStorage _mediaStorage;

    public DailySymptomReportsController(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        CloudinaryMediaStorage mediaStorage)
    {
        _context = context;
        _environment = environment;
        _mediaStorage = mediaStorage;
    }


    // GET: api/daily-symptom-reports/today/1
    [HttpGet("today/{babyId:int}")]
    public async Task<IActionResult> GetToday(int babyId)
    {
        if (!await CanViewBaby(babyId))
            return NotFound();

        var today = GetSofiaDate();

        var report = await _context.SymptomReports
            .Include(r => r.Versions)
                .ThenInclude(v => v.Symptoms)
                    .ThenInclude(s => s.SymptomType)
            .Include(r => r.Versions)
                .ThenInclude(v => v.Symptoms)
                    .ThenInclude(s => s.Answers)
                        .ThenInclude(a => a.Question)
            .Include(r => r.Versions)
                .ThenInclude(v => v.Symptoms)
                    .ThenInclude(s => s.Files)
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.BabyId == babyId && r.ReportDate == today);

        if (report == null || !report.Versions.Any())
        {
            return Ok(new
            {
                reportExists = report != null,
                hasSavedVersion = false,
                reportDate = today
            });
        }

        var latest = report.Versions
            .OrderByDescending(v => v.VersionNumber)
            .First();

        return Ok(CreateVersionResponse(report, latest, true));
    }


    // POST: api/daily-symptom-reports
    [HttpPost]
    [RequestSizeLimit(210_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 210_000_000)]
    public async Task<IActionResult> Save(
        [FromForm] SaveDailySymptomReportRequest request)
    {
        if (request.BabyId <= 0)
            return BadRequest("Invalid baby ID.");

        if (!await OwnsBaby(request.BabyId))
            return NotFound();

        if (request.Symptoms == null || request.Symptoms.Count == 0)
            return BadRequest("At least one symptom is required.");

        const long maxFileSize = 20 * 1024 * 1024;
        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".webp",
            ".mp4", ".webm", ".mov"
        };

        // Validate symptoms, answers and files before saving.
        foreach (var item in request.Symptoms)
        {
            if (item.SymptomTypeId <= 0)
                return BadRequest("Invalid symptom type.");

            var symptomType = await _context.SymptomTypes
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t =>
                    t.SymptomTypeId == item.SymptomTypeId &&
                    t.IsActive);

            if (symptomType == null)
                return BadRequest("A selected symptom type is invalid.");

            if (item.Answers == null)
                return BadRequest("Answers cannot be null.");

            if (item.Answers.GroupBy(a => a.QuestionId).Any(g => g.Count() > 1))
                return BadRequest("Duplicate answers were submitted.");

            foreach (var answer in item.Answers)
            {
                var question = symptomType.Questions
                    .FirstOrDefault(q => q.QuestionId == answer.QuestionId);

                if (question == null)
                    return BadRequest(
                        "A question does not belong to the selected symptom.");

                var value = answer.AnswerValue?.Trim();

                if (question.IsRequired && string.IsNullOrWhiteSpace(value))
                    return BadRequest(
                        "A required question has not been answered.");

                if (!QuestionChoiceCatalog.IsValidAnswer(
                    question.QuestionId, false, question.AnswerType, question.Options, value))
                {
                    return BadRequest("An answer contains an invalid option.");
                }
            }

            foreach (var question in symptomType.Questions.Where(q => q.IsRequired))
            {
                var submittedAnswer = item.Answers.FirstOrDefault(
                    a => a.QuestionId == question.QuestionId);

                if (string.IsNullOrWhiteSpace(submittedAnswer?.AnswerValue))
                    return BadRequest(
                        "A required question has not been answered.");
            }

            var files = item.Files ?? new List<IFormFile>();

            if (files.Count > 10)
                return BadRequest(
                    "You can upload a maximum of 10 files per symptom.");

            foreach (var file in files)
            {
                var extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                    return BadRequest(
                        $"File type {extension} is not allowed.");

                if (file.Length == 0 || file.Length > maxFileSize)
                    return BadRequest(
                        "Each file must be larger than 0 and no larger than 20 MB.");
            }
        }

        if (request.Symptoms.Any(symptom => symptom.Files?.Count > 0) && !_mediaStorage.IsConfigured)
            return StatusCode(503, new { message = "Cloudinary не е настроен. Качването на файлове ще бъде налично след конфигурирането му." });

        var today = GetSofiaDate();
        var now = DateTime.UtcNow;

        var savedPaths = new List<string>();

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Find or create today's report.
            var report = await _context.SymptomReports
                .FirstOrDefaultAsync(r =>
                    r.BabyId == request.BabyId &&
                    r.ReportDate == today);

            if (report == null)
            {
                report = new SymptomReport
                {
                    BabyId = request.BabyId,
                    ReportDate = today,
                    CreatedAt = now
                };

                _context.SymptomReports.Add(report);
                await _context.SaveChangesAsync();
            }

            // Calculate the next immutable version number.
            var previousVersionNumber = await _context.SymptomReportVersions
                .Where(v => v.ReportId == report.ReportId)
                .Select(v => (int?)v.VersionNumber)
                .MaxAsync() ?? 0;

            var newVersion = new SymptomReportVersion
            {
                ReportId = report.ReportId,
                VersionNumber = previousVersionNumber + 1,
                SavedAt = now
            };

            var versionSymptoms = new List<SymptomReportVersionSymptom>();

            foreach (var item in request.Symptoms)
            {
                var versionSymptom = new SymptomReportVersionSymptom
                {
                    SymptomTypeId = item.SymptomTypeId,
                    Description = item.Description,
                    Answers = item.Answers
                        .Where(a => !string.IsNullOrWhiteSpace(a.AnswerValue))
                        .Select(a => new SymptomReportVersionAnswer
                        {
                            QuestionId = a.QuestionId,
                            AnswerValue = a.AnswerValue!.Trim()
                        })
                        .ToList()
                };

                newVersion.Symptoms.Add(versionSymptom);
                versionSymptoms.Add(versionSymptom);
            }

            _context.SymptomReportVersions.Add(newVersion);

            // Save first so every symptom receives its database ID.
            await _context.SaveChangesAsync();

            // Save each file against the correct version symptom.
            var fileRecords = new List<SymptomReportVersionFile>();

            for (var i = 0; i < request.Symptoms.Count; i++)
            {
                var versionSymptom = versionSymptoms[i];
                var files = request.Symptoms[i].Files
                    ?? new List<IFormFile>();

                if (files.Count == 0)
                    continue;

                foreach (var file in files)
                {
                    var cloudAsset = await _mediaStorage.UploadAsync(file, "symptoms");

                    fileRecords.Add(new SymptomReportVersionFile
                    {
                        VersionSymptomId = versionSymptom.VersionSymptomId,
                        FileName = Path.GetFileName(file.FileName),
                        StoredFileName = string.Empty,
                        StorageUrl = cloudAsset.SecureUrl,
                        StoragePublicId = cloudAsset.PublicId,
                        ContentType = file.ContentType,
                        FileSize = file.Length,
                        UploadedAt = DateTime.UtcNow
                    });
                }
            }

            if (fileRecords.Count > 0)
            {
                _context.SymptomReportVersionFiles.AddRange(fileRecords);
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Daily symptom report and attachments saved successfully.",
                reportId = report.ReportId,
                versionId = newVersion.VersionId,
                versionNumber = newVersion.VersionNumber,
                reportDate = report.ReportDate,
                savedAt = newVersion.SavedAt,
                symptoms = versionSymptoms.Select(s => new
                {
                    versionSymptomId = s.VersionSymptomId,
                    symptomTypeId = s.SymptomTypeId
                }),
                files = fileRecords.Select(f => new
                {
                    f.FileId,
                    f.VersionSymptomId,
                    f.FileName,
                    f.ContentType,
                    f.FileSize
                })
            });
        }
        catch
        {
            // Remove files written to disk if saving fails.
            foreach (var path in savedPaths)
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            throw;
        }
    }


    // POST: api/daily-symptom-reports/upload/5
    [HttpPost("upload/{versionSymptomId:int}")]
    [RequestSizeLimit(210_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 210_000_000)]
    public async Task<IActionResult> UploadFiles(
        int versionSymptomId,
        [FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest("Please select at least one file.");

        if (files.Count > 10)
            return BadRequest("You can upload a maximum of 10 files at once.");

        const long maxFileSize = 20 * 1024 * 1024;

        var versionSymptom = await _context.SymptomReportVersionSymptoms
            .Include(s => s.Version)
                .ThenInclude(v => v.Report)
            .FirstOrDefaultAsync(s => s.VersionSymptomId == versionSymptomId);

        if (versionSymptom?.Version?.Report == null)
            return NotFound();

        if (!await OwnsBaby(versionSymptom.Version.Report.BabyId))
            return NotFound();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".mp4", ".webm", ".mov" };

        foreach (var file in files)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest($"File type {extension} is not allowed.");

            if (file.Length == 0 || file.Length > maxFileSize)
                return BadRequest("Each file must be larger than 0 and no larger than 20 MB.");
        }

        if (!_mediaStorage.IsConfigured)
            return StatusCode(503, new { message = "Cloudinary не е настроен. Качването на файлове ще бъде налично след конфигурирането му." });

        var records = new List<SymptomReportVersionFile>();

        try
        {
            foreach (var file in files)
            {
                var cloudAsset = await _mediaStorage.UploadAsync(file, "symptoms");

                records.Add(new SymptomReportVersionFile
                {
                    VersionSymptomId = versionSymptomId,
                    FileName = Path.GetFileName(file.FileName),
                    StoredFileName = string.Empty,
                    StorageUrl = cloudAsset.SecureUrl,
                    StoragePublicId = cloudAsset.PublicId,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    UploadedAt = DateTime.UtcNow
                });
            }

            _context.SymptomReportVersionFiles.AddRange(records);
            await _context.SaveChangesAsync();
        }
        catch
        {
            throw;
        }

        return Ok(new
        {
            message = "Files uploaded successfully.",
            files = records.Select(f => new
            {
                f.FileId,
                f.FileName,
                f.ContentType,
                f.FileSize
            })
        });
    }

    // GET: api/daily-symptom-reports/files/82
    [HttpGet("files/{versionSymptomId:int}")]
    public async Task<IActionResult> GetSymptomFiles(int versionSymptomId)
    {
        var symptom = await _context.SymptomReportVersionSymptoms
            .Include(s => s.Version)
                .ThenInclude(v => v.Report)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.VersionSymptomId == versionSymptomId);

        if (symptom?.Version?.Report == null)
            return NotFound();

        if (!await CanViewBaby(symptom.Version.Report.BabyId))
            return NotFound();

        var files = await _context.SymptomReportVersionFiles
            .Where(f => f.VersionSymptomId == versionSymptomId)
            .OrderBy(f => f.UploadedAt)
            .AsNoTracking()
            .Select(f => new
            {
                f.FileId,
                f.FileName,
                f.ContentType,
                f.FileSize,
                f.UploadedAt
            })
            .ToListAsync();

        return Ok(files);
    }

    // GET: api/daily-symptom-reports/file/1
    [HttpGet("file/{fileId:int}")]
    public async Task<IActionResult> GetSymptomFile(int fileId)
    {
        var file = await _context.SymptomReportVersionFiles
            .Include(f => f.VersionSymptom)
                .ThenInclude(s => s.Version)
                    .ThenInclude(v => v.Report)
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FileId == fileId);

        if (file?.VersionSymptom?.Version?.Report == null)
            return NotFound();

        if (!await CanViewBaby(file.VersionSymptom.Version.Report.BabyId))
            return NotFound();

        if (!string.IsNullOrWhiteSpace(file.StorageUrl) && !string.IsNullOrWhiteSpace(file.StoragePublicId))
        {
            var cloudBytes = await _mediaStorage.DownloadAsync(file.StoragePublicId, file.StorageUrl, file.ContentType);
            return File(cloudBytes, file.ContentType, enableRangeProcessing: false);
        }

        var uploadFolder = Path.Combine(
            _environment.ContentRootPath,
            "uploads");

        var filePath = Path.Combine(uploadFolder, file.StoredFileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound("The file was not found on the server.");

        return PhysicalFile(
            filePath,
            file.ContentType,
            enableRangeProcessing: true);
    }


    // GET: api/daily-symptom-reports/history/1
    [HttpGet("history/{babyId:int}")]
    public async Task<IActionResult> GetHistory(int babyId)
    {
        if (!await CanViewBaby(babyId))
            return NotFound();

        var reports = await _context.SymptomReports
            .Where(r => r.BabyId == babyId)
            .Include(r => r.Versions)
            .AsNoTracking()
            .OrderByDescending(r => r.ReportDate)
            .ToListAsync();

        var history = reports.Select(r => new
        {
            reportId = r.ReportId,
            reportDate = r.ReportDate,
            versions = r.Versions
                .OrderBy(v => v.VersionNumber)
                .Select(v => new
                {
                    versionId = v.VersionId,
                    versionNumber = v.VersionNumber,
                    savedAt = v.SavedAt
                })
        });

        return Ok(history);
    }

    // GET: api/daily-symptom-reports/versions/5


    [HttpGet("versions/{versionId:int}")]
    public async Task<IActionResult> GetVersion(int versionId)
    {
        var version = await _context.SymptomReportVersions
            .Include(v => v.Report)
            .Include(v => v.Symptoms)
                .ThenInclude(s => s.SymptomType)
            .Include(v => v.Symptoms)
                .ThenInclude(s => s.Answers)
                    .ThenInclude(a => a.Question)
            .Include(v => v.Symptoms)
                .ThenInclude(s => s.Files)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VersionId == versionId);

        if (version == null || version.Report == null)
            return NotFound();

        if (!await CanViewBaby(version.Report.BabyId))
            return NotFound();

        var latestVersionNumber = await _context.SymptomReportVersions
            .Where(v => v.ReportId == version.ReportId)
            .MaxAsync(v => v.VersionNumber);

        var isLatestVersion = version.VersionNumber == latestVersionNumber;

        return Ok(CreateVersionResponse(
            version.Report,
            version,
            isLatestVersion));
    }



    private async Task<bool> OwnsBaby(int babyId)
    {
        if (User.IsInRole("Admin")) return true;
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(parentId))
            return false;

        return await _context.Babies.AnyAsync(b =>
            b.BabyId == babyId && b.ParentId == parentId);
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

    private static DateOnly GetSofiaDate()
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
        var localTime = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow, timeZone);

        return DateOnly.FromDateTime(localTime);
    }


    private static object CreateVersionResponse(
        SymptomReport report,
        SymptomReportVersion version,
        bool isLatestVersion)
    {
        return new
        {
            reportId = report.ReportId,
            reportDate = report.ReportDate,
            versionId = version.VersionId,
            versionNumber = version.VersionNumber,
            savedAt = version.SavedAt,
            isLatestVersion = isLatestVersion,

            symptoms = version.Symptoms.Select(s => new
            {
                versionSymptomId = s.VersionSymptomId,
                symptomTypeId = s.SymptomTypeId,
                symptomName = s.SymptomType?.Name,
                description = s.Description,

                answers = s.Answers.Select(a => new
                {
                    questionId = a.QuestionId,
                    questionText = a.Question?.QuestionText,
                    answerValue = a.AnswerValue
                }),

                files = s.Files.Select(f => new
                {
                    f.FileId,
                    f.FileName,
                    f.ContentType,
                    f.FileSize,
                    f.UploadedAt
                })
            })
        };
    }

}
