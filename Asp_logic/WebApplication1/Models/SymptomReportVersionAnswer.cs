using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_report_version_answers")]
public class SymptomReportVersionAnswer
{
    [Key]
    [Column("version_answer_id")]
    public int VersionAnswerId { get; set; }

    [Required]
    [Column("version_symptom_id")]
    public int VersionSymptomId { get; set; }

    [Required]
    [Column("question_id")]
    public int QuestionId { get; set; }

    [Column("answer_value")]
    public string? AnswerValue { get; set; }

    [ForeignKey(nameof(VersionSymptomId))]
    public SymptomReportVersionSymptom? VersionSymptom { get; set; }

    [ForeignKey(nameof(QuestionId))]
    public SymptomQuestion? Question { get; set; }
}

