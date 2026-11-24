using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

[Table("food_diary_requests")]
public class FoodDiaryRequest
{
    [Key, Column("request_id")]
    public int RequestId { get; set; }

    [Required, Column("baby_id")]
    public int BabyId { get; set; }

    [Required, MaxLength(450), Column("parent_id")]
    public string ParentId { get; set; } = string.Empty;

    [Required, MaxLength(450), Column("healthcare_professional_id")]
    public string HealthcareProfessionalId { get; set; } = string.Empty;

    [Required, Column("requested_date")]
    public DateOnly RequestedDate { get; set; }

    [MaxLength(500), Column("message")]
    public string? Message { get; set; }

    [Required, MaxLength(20), Column("status")]
    public string Status { get; set; } = "Pending";

    [Column("requested_at")]
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }

    public Baby? Baby { get; set; }
    public IdentityUser? Parent { get; set; }
    public IdentityUser? HealthcareProfessional { get; set; }
}
