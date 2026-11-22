using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptoms")]
public class Symptom
{
    [Key]
    [Column("symptom_id")]
    public int SymptomId { get; set; }

    [Required]
    [Column("baby_id")]
    public int BabyId { get; set; }

    [Required]
    [Column("symptom")]
    public string SymptomName { get; set; } = string.Empty;

    [Required]
    [Column("date")]
    public DateTime Date { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("symptom_type_id")]
    public int? SymptomTypeId { get; set; }

    [ForeignKey(nameof(BabyId))]
    public Baby? Baby { get; set; }

    [ForeignKey(nameof(SymptomTypeId))]
    public SymptomType? SymptomType { get; set; }

    public ICollection<SymptomAnswer> Answers { get; set; }
        = new List<SymptomAnswer>();

    public ICollection<SymptomReportFile> Files { get; set; }
        = new List<SymptomReportFile>();
}