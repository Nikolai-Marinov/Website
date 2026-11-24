using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/parent/food-diary-requests")]
[Authorize(Roles = "Parent")]
public class ParentFoodDiaryRequestsController(
    ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetRequests()
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (parentId is null) return Unauthorized();
        var requests = await db.FoodDiaryRequests.AsNoTracking()
            .Where(request => request.ParentId == parentId)
            .Include(request => request.Baby)
            .Include(request => request.HealthcareProfessional)
            .OrderBy(request => request.Status == "Pending" ? 0 : 1)
            .ThenByDescending(request => request.RequestedAt)
            .Select(request => new
            {
                request.RequestId,
                request.BabyId,
                childName = request.Baby!.Name,
                request.RequestedDate,
                request.Message,
                request.Status,
                request.RequestedAt,
                request.CompletedAt,
                healthcareProfessional = request.HealthcareProfessional!.Email
            })
            .ToListAsync();
        return Ok(requests);
    }

    [HttpPost("{requestId:int}/complete")]
    public async Task<IActionResult> Complete(int requestId)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (parentId is null) return Unauthorized();
        var request = await db.FoodDiaryRequests.FirstOrDefaultAsync(item => item.RequestId == requestId && item.ParentId == parentId);
        if (request is null) return NotFound();
        if (request.Status == "Completed") return Ok(new { message = "Дневникът вече е отбелязан като попълнен." });

        var hasEntries = await db.FoodDiaryEntries.AnyAsync(entry =>
            entry.BabyId == request.BabyId && entry.EntryDate == request.RequestedDate);
        if (!hasEntries)
            return BadRequest(new { message = "Добавете поне едно хранене за заявената дата, преди да отбележите дневника като попълнен." });

        request.Status = "Completed";
        request.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new { message = "Дневникът е отбелязан като попълнен." });
    }
}
