
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("treatments")]
public class Treatment
{
    [Key]
    [Column("treatment_id")]
    public int TreatmentId { get; set; }

    [Required]
    [Column("treatment_type_id")]
    public int TreatmentTypeId { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("display_order")]
    public int DisplayOrder { get; set; }

    [ForeignKey(nameof(TreatmentTypeId))]
    public TreatmentType? TreatmentType { get; set; }
}
