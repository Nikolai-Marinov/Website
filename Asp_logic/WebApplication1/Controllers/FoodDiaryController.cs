using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/food-diary")]
[Authorize]
public class FoodDiaryController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environment;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov" };
    private const long MaxFileSize = 20 * 1024 * 1024;

    public FoodDiaryController(ApplicationDbContext db, IWebHostEnvironment environment)
    { _db = db; _environment = environment; }

    [HttpPost]
    [RequestSizeLimit(210_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 210_000_000)]
    public async Task<IActionResult> Save([FromForm] SaveFoodDiaryEntryRequest request)
    {
        if (request.BabyId <= 0 || !await OwnsBaby(request.BabyId)) return NotFound();
        if (request.EntryDate == default || request.EntryDate > GetSofiaDate()) return BadRequest("Diary date cannot be in the future.");
        if (string.IsNullOrWhiteSpace(request.MealType) || string.IsNullOrWhiteSpace(request.FoodName)) return BadRequest("Meal type and food are required.");
        if (request.Files.Count > 10) return BadRequest("You can upload a maximum of 10 files per entry.");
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
        var folder = Path.Combine(_environment.ContentRootPath, "food-diary-files");
        Directory.CreateDirectory(folder);
        var savedPaths = new List<string>();
        try {
            foreach (var file in request.Files) {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var stored = $"{Guid.NewGuid():N}{ext}";
                var path = Path.Combine(folder, stored);
                await using (var stream = new FileStream(path, FileMode.CreateNew)) await file.CopyToAsync(stream);
                savedPaths.Add(path);
                entry.Files.Add(new FoodDiaryFile { FileName = Path.GetFileName(file.FileName), StoredFileName = stored, ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, FileSize = file.Length });
            }
            _db.FoodDiaryEntries.Add(entry);
            await _db.SaveChangesAsync();
            return Ok(new { entryId = entry.EntryId, message = "Food diary entry saved." });
        } catch {
            foreach (var path in savedPaths) if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            throw;
        }
    }

    [HttpGet("{babyId:int}")]
    public async Task<IActionResult> History(int babyId)
    {
        if (!await OwnsBaby(babyId)) return NotFound();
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
        if (file?.Entry == null || !await OwnsBaby(file.Entry.BabyId)) return NotFound();
        var path = Path.Combine(_environment.ContentRootPath, "food-diary-files", file.StoredFileName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, file.ContentType, enableRangeProcessing: true) : NotFound();
    }

    private async Task<bool> OwnsBaby(int babyId) {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrEmpty(parentId) && await _db.Babies.AnyAsync(b => b.BabyId == babyId && b.ParentId == parentId);
    }
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static DateOnly GetSofiaDate() {
        var tz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));
    }
}
