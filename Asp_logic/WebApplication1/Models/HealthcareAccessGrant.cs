using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

[Table("healthcare_access_grants")]
public class HealthcareAccessGrant
{
    [Key, Column("grant_id")]
    public int GrantId { get; set; }

    [Required, MaxLength(450), Column("parent_id")]
    public string ParentId { get; set; } = string.Empty;

    [Required, MaxLength(450), Column("healthcare_professional_id")]
    public string HealthcareProfessionalId { get; set; } = string.Empty;

    [Column("granted_at")]
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;

    public IdentityUser? Parent { get; set; }
    public IdentityUser? HealthcareProfessional { get; set; }
}
