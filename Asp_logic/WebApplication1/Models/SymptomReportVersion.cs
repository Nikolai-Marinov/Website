using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_report_versions")]
public class SymptomReportVersion
{
    [Key]
    [Column("version_id")]
    public int VersionId { get; set; }

    [Required]
    [Column("report_id")]
    public int ReportId { get; set; }

    [Required]
    [Column("version_number")]
    public int VersionNumber { get; set; }

    [Required]
    [Column("saved_at")]
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(ReportId))]
    public SymptomReport? Report { get; set; }

    public ICollection<SymptomReportVersionSymptom> Symptoms { get; set; }
        = new List<SymptomReportVersionSymptom>();
}
