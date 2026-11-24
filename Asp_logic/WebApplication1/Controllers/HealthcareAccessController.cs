using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/medical-access")]
[Authorize(Roles = "Parent")]
public class HealthcareAccessController(
    ApplicationDbContext db,
    UserManager<IdentityUser> userManager) : ControllerBase
{
    [HttpGet("available")]
    public async Task<IActionResult> Available()
    {
        var professionals = await userManager.GetUsersInRoleAsync("HealthcareProfessional");
        return Ok(professionals.Select(user => new { user.Email }));
    }

    [HttpGet]
    public async Task<IActionResult> MyGrants()
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var grants = await db.HealthcareAccessGrants.AsNoTracking()
            .Where(grant => grant.ParentId == parentId)
            .Include(grant => grant.HealthcareProfessional)
            .OrderByDescending(grant => grant.GrantedAt)
            .Select(grant => new { grant.GrantId, email = grant.HealthcareProfessional!.Email, grant.GrantedAt })
            .ToListAsync();
        return Ok(grants);
    }

    [HttpPost]
    public async Task<IActionResult> Grant([FromBody] GrantHealthcareAccessRequest request)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var professional = await userManager.FindByEmailAsync(request.Email.Trim());
        if (professional is null || !await userManager.IsInRoleAsync(professional, "HealthcareProfessional"))
            return BadRequest(new { message = "Няма регистрирано медицинско лице с този имейл." });

        var exists = await db.HealthcareAccessGrants.AnyAsync(grant =>
            grant.ParentId == parentId && grant.HealthcareProfessionalId == professional.Id);
        if (exists) return Conflict(new { message = "Достъпът вече е предоставен." });

        db.HealthcareAccessGrants.Add(new HealthcareAccessGrant
        {
            ParentId = parentId,
            HealthcareProfessionalId = professional.Id,
            GrantedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return Ok(new { message = "Достъпът е предоставен." });
    }

    [HttpDelete("{grantId:int}")]
    public async Task<IActionResult> Revoke(int grantId)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var grant = await db.HealthcareAccessGrants.FirstOrDefaultAsync(item => item.GrantId == grantId && item.ParentId == parentId);
        if (grant is null) return NotFound();
        db.HealthcareAccessGrants.Remove(grant);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

public class GrantHealthcareAccessRequest { public string Email { get; set; } = ""; }
