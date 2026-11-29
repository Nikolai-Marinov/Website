using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/parent/notifications")]
[Authorize(Roles = "Parent")]
public class ParentNotificationsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetNotifications()
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (parentId is null) return Unauthorized();

        var notifications = await db.ParentNotifications.AsNoTracking()
            .Where(item => item.ParentId == parentId)
            .Include(item => item.Baby)
            .Include(item => item.HealthcareProfessional)
            .OrderByDescending(item => item.CreatedAt)
            .Select(item => new
            {
                item.NotificationId,
                item.BabyId,
                childName = item.Baby!.Name,
                item.Message,
                item.CreatedAt,
                item.ReadAt,
                healthcareProfessional = item.HealthcareProfessional!.Email
            })
            .ToListAsync();

        return Ok(notifications);
    }

    [HttpPost("{notificationId:int}/read")]
    public async Task<IActionResult> MarkRead(int notificationId)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (parentId is null) return Unauthorized();

        var notification = await db.ParentNotifications.FirstOrDefaultAsync(item =>
            item.NotificationId == notificationId && item.ParentId == parentId);
        if (notification is null) return NotFound();

        notification.ReadAt ??= DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new { message = "Известието е отбелязано като прочетено." });
    }
}
