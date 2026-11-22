
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("treatment_types")]
public class TreatmentType
{
    [Key]
    [Column("treatment_type_id")]
    public int TreatmentTypeId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("display_order")]
    public int DisplayOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    public ICollection<Treatment> Treatments { get; set; }
        = new List<Treatment>();

    public ICollection<TreatmentQuestion> Questions { get; set; }
    = new List<TreatmentQuestion>();

}
