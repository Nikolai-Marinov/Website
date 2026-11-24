using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

[Table("parent_profiles")]
public class ParentProfile
{
    [Key, MaxLength(450), Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(120), Column("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }
}
