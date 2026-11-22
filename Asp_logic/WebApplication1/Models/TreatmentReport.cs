
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("treatment_reports")]
public class TreatmentReport
{
    [Key]
    [Column("treatment_report_id")]
    public int TreatmentReportId { get; set; }

    [Required]
    [Column("baby_id")]
    public int BabyId { get; set; }

    [Required]
    [Column("treatment_id")]
    public int TreatmentId { get; set; }

    [Column("recorded_at")]
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(BabyId))]
    public Baby? Baby { get; set; }

    [ForeignKey(nameof(TreatmentId))]
    public Treatment? Treatment { get; set; }

    public ICollection<TreatmentAnswer> Answers { get; set; }
        = new List<TreatmentAnswer>();

    public ICollection<TreatmentReportFile> Files { get; set; }
        = new List<TreatmentReportFile>();
}
