using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/information-messages")]
[Authorize(Roles = "Parent,Admin,HealthcareProfessional")]
public class InformationMessagesController(
    ApplicationDbContext db,
    UserManager<IdentityUser> userManager) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMessages()
    {
        var messages = await db.InformationMessages.AsNoTracking()
            .OrderByDescending(item => item.CreatedAt)
            .Select(item => new
            {
                item.MessageId,
                item.Title,
                item.Message,
                item.AuthorName,
                item.AuthorRole,
                item.CreatedAt
            })
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HealthcareProfessional")]
    public async Task<IActionResult> CreateMessage([FromBody] CreateInformationMessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { message = "Въведете текст на съобщението." });

        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (authorId is null) return Unauthorized();

        var author = await userManager.FindByIdAsync(authorId);
        if (author is null) return Unauthorized();

        var roles = await userManager.GetRolesAsync(author);
        var isAdmin = roles.Contains("Admin");
        var informationMessage = new InformationMessage
        {
            Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
            Message = request.Message.Trim(),
            AuthorId = author.Id,
            AuthorName = author.Email ?? "Екипът на Детско здраве",
            AuthorRole = isAdmin ? "Администратор" : "Медицинско лице",
            CreatedAt = DateTime.UtcNow
        };

        db.InformationMessages.Add(informationMessage);
        await db.SaveChangesAsync();

        return Ok(new
        {
            informationMessage.MessageId,
            informationMessage.Title,
            informationMessage.Message,
            informationMessage.AuthorName,
            informationMessage.AuthorRole,
            informationMessage.CreatedAt
        });
    }
}

public class CreateInformationMessageRequest
{
    [MaxLength(160)]
    public string? Title { get; set; }

    [Required, MaxLength(5000)]
    public string Message { get; set; } = string.Empty;
}
