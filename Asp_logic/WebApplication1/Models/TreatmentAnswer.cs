
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("treatment_answers")]
public class TreatmentAnswer
{
    [Key]
    [Column("answer_id")]
    public int AnswerId { get; set; }

    [Required]
    [Column("treatment_report_id")]
    public int TreatmentReportId { get; set; }

    [Required]
    [Column("question_id")]
    public int QuestionId { get; set; }

    [Column("answer_value")]
    public string? AnswerValue { get; set; }

    [ForeignKey(nameof(TreatmentReportId))]
    public TreatmentReport? TreatmentReport { get; set; }

    [ForeignKey(nameof(QuestionId))]
    public TreatmentQuestion? Question { get; set; }
}
