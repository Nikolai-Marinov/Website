using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/food-diary")]
[Authorize]
public class FoodDiaryController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environment;
    private readonly CloudinaryMediaStorage _mediaStorage;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov" };
    private const long MaxFileSize = 20 * 1024 * 1024;

    public FoodDiaryController(ApplicationDbContext db, IWebHostEnvironment environment, CloudinaryMediaStorage mediaStorage)
    { _db = db; _environment = environment; _mediaStorage = mediaStorage; }

    [HttpPost]
    [RequestSizeLimit(210_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 210_000_000)]
    public async Task<IActionResult> Save([FromForm] SaveFoodDiaryEntryRequest request)
    {
        if (request.BabyId <= 0 || !await OwnsBaby(request.BabyId)) return NotFound();
        if (request.EntryDate == default || request.EntryDate > GetSofiaDate()) return BadRequest("Diary date cannot be in the future.");
        if (string.IsNullOrWhiteSpace(request.MealType) || string.IsNullOrWhiteSpace(request.FoodName)) return BadRequest("Meal type and food are required.");
        if (request.Files.Count > 10) return BadRequest("You can upload a maximum of 10 files per entry.");
        if (request.Files.Count > 0 && !_mediaStorage.IsConfigured) return StatusCode(503, new { message = "Cloudinary не е настроен. Качването на файлове ще бъде налично след конфигурирането му." });
        foreach (var file in request.Files)
            if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName)) || file.Length == 0 || file.Length > MaxFileSize)
                return BadRequest("Each attachment must be an image or video no larger than 20 MB.");

        var entry = new FoodDiaryEntry {
            BabyId = request.BabyId, EntryDate = request.EntryDate,
            MealTime = request.MealTime.Trim(), MealType = request.MealType.Trim(),
            FoodName = request.FoodName.Trim(), Portion = Clean(request.Portion),
            AmountEaten = Clean(request.AmountEaten), IsNewFood = request.IsNewFood,
            Reaction = Clean(request.Reaction), Symptoms = Clean(request.Symptoms),
            Notes = Clean(request.Notes), RecordedAt = DateTime.UtcNow
        };
        try {
            foreach (var file in request.Files) {
                var cloudAsset = await _mediaStorage.UploadAsync(file, "food-diary");
                entry.Files.Add(new FoodDiaryFile { FileName = Path.GetFileName(file.FileName), StoredFileName = "", StorageUrl = cloudAsset.SecureUrl, StoragePublicId = cloudAsset.PublicId, ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, FileSize = file.Length });
            }
            _db.FoodDiaryEntries.Add(entry);
            await _db.SaveChangesAsync();
            return Ok(new { entryId = entry.EntryId, message = "Food diary entry saved." });
        } catch { throw; }
    }

    [HttpGet("{babyId:int}")]
    public async Task<IActionResult> History(int babyId)
    {
        if (!await CanViewBaby(babyId)) return NotFound();
        var entries = await _db.FoodDiaryEntries.Include(e => e.Files).AsNoTracking()
            .Where(e => e.BabyId == babyId).OrderByDescending(e => e.EntryDate).ThenByDescending(e => e.MealTime).ThenByDescending(e => e.RecordedAt)
            .Select(e => new { e.EntryId, e.EntryDate, e.MealTime, e.MealType, e.FoodName, e.Portion, e.AmountEaten, e.IsNewFood, e.Reaction, e.Symptoms, e.Notes, e.RecordedAt,
                files = e.Files.Select(f => new { f.FileId, f.FileName, f.ContentType, f.FileSize }) }).ToListAsync();
        return Ok(entries);
    }

    [HttpGet("files/{fileId:int}")]
    public async Task<IActionResult> GetFile(int fileId)
    {
        var file = await _db.FoodDiaryFiles.Include(f => f.Entry).AsNoTracking().FirstOrDefaultAsync(f => f.FileId == fileId);
        if (file?.Entry == null || !await CanViewBaby(file.Entry.BabyId)) return NotFound();
        if (!string.IsNullOrWhiteSpace(file.StorageUrl) && !string.IsNullOrWhiteSpace(file.StoragePublicId)) {
            var cloudBytes = await _mediaStorage.DownloadAsync(file.StoragePublicId, file.StorageUrl, file.ContentType);
            return File(cloudBytes, file.ContentType, enableRangeProcessing: false);
        }
        var path = Path.Combine(_environment.ContentRootPath, "food-diary-files", file.StoredFileName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, file.ContentType, enableRangeProcessing: true) : NotFound();
    }

    private async Task<bool> OwnsBaby(int babyId) {
        if (User.IsInRole("Admin")) return true;
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(parentId) && await _db.Babies.AnyAsync(b => b.BabyId == babyId && b.ParentId == parentId);
    }
    private async Task<bool> CanViewBaby(int babyId) {
        if (await OwnsBaby(babyId)) return true;
        if (!User.IsInRole("HealthcareProfessional")) return false;
        var professionalId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(professionalId) && await _db.HealthcareAccessGrants.AnyAsync(grant =>
            grant.HealthcareProfessionalId == professionalId &&
            _db.Babies.Any(baby => baby.BabyId == babyId && baby.ParentId == grant.ParentId));
    }
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static DateOnly GetSofiaDate() {
        var tz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));
    }
}
