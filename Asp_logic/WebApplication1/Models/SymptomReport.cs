using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_reports")]
public class SymptomReport
{
    [Key]
    [Column("report_id")]
    public int ReportId { get; set; }

    [Required]
    [Column("baby_id")]
    public int BabyId { get; set; }

    [Required]
    [Column("report_date")]
    public DateOnly ReportDate { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(BabyId))]
    public Baby? Baby { get; set; }

    public ICollection<SymptomReportVersion> Versions { get; set; }
        = new List<SymptomReportVersion>();
}

