
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/babies")]
[Authorize(Roles = "Parent,Admin")]
public class BabiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BabiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /api/babies
    // Returns only the authenticated parent's babies.
    [HttpGet]
    public async Task<IActionResult> GetMyBabies()
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (parentId is null)
            return Unauthorized();

        var query = _context.Babies.AsNoTracking();
        if (!User.IsInRole("Admin"))
            query = query.Where(b => b.ParentId == parentId);

        var babies = await query
            .Select(b => new
            {
                b.BabyId,
                b.Name,
                b.BirthDate,
                b.Gender
            })
            .ToListAsync();

        return Ok(babies);
    }

    // POST: /api/babies
    // Associates the new baby with the authenticated parent.
    [HttpPost]
    public async Task<IActionResult> CreateBaby(
        [FromBody] CreateBabyRequest request)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (parentId is null)
            return Unauthorized();

        if (request.BirthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            return BadRequest(new { message = "Birth date cannot be in the future." });

        var baby = new Baby
        {
            ParentId = parentId,
            Name = request.Name,
            BirthDate = request.BirthDate,
            Gender = request.Gender
        };

        _context.Babies.Add(baby);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            baby.BabyId,
            baby.Name,
            baby.BirthDate,
            baby.Gender
        });
    }
}

public class CreateBabyRequest
{
    public string Name { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string? Gender { get; set; }
}
