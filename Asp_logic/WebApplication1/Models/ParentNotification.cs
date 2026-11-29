using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

[Table("parent_notifications")]
public class ParentNotification
{
    [Key, Column("notification_id")]
    public int NotificationId { get; set; }

    [Required, MaxLength(450), Column("parent_id")]
    public string ParentId { get; set; } = string.Empty;

    [Required, Column("baby_id")]
    public int BabyId { get; set; }

    [Required, MaxLength(450), Column("healthcare_professional_id")]
    public string HealthcareProfessionalId { get; set; } = string.Empty;

    [Required, MaxLength(500), Column("message")]
    public string Message { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("read_at")]
    public DateTime? ReadAt { get; set; }

    public Baby? Baby { get; set; }
    public IdentityUser? Parent { get; set; }
    public IdentityUser? HealthcareProfessional { get; set; }
}
