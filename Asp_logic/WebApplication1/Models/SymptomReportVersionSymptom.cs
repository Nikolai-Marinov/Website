using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_report_version_symptoms")]
public class SymptomReportVersionSymptom
{
    [Key]
    [Column("version_symptom_id")]
    public int VersionSymptomId { get; set; }

    [Required]
    [Column("version_id")]
    public int VersionId { get; set; }

    [Required]
    [Column("symptom_type_id")]
    public int SymptomTypeId { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [ForeignKey(nameof(VersionId))]
    public SymptomReportVersion? Version { get; set; }

    [ForeignKey(nameof(SymptomTypeId))]
    public SymptomType? SymptomType { get; set; }

    public ICollection<SymptomReportVersionAnswer> Answers { get; set; }
        = new List<SymptomReportVersionAnswer>();

    public ICollection<SymptomReportVersionFile> Files { get; set; }
    = new List<SymptomReportVersionFile>();

}
