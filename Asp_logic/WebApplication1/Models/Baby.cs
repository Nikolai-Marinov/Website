
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("babies")]
public class Baby
{
    [Key]
    [Column("baby_id")]
    public int BabyId { get; set; }

    [Required]
    [Column("parent_id")]
    public string ParentId { get; set; } = string.Empty;

    [Required]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("birth_date")]
    public DateOnly BirthDate { get; set; }

    [Column("gender")]
    public string? Gender { get; set; }

    [ForeignKey(nameof(ParentId))]
    public Microsoft.AspNetCore.Identity.IdentityUser? Parent { get; set; }

    public ICollection<Symptom> Symptoms { get; set; } = new List<Symptom>();
}
