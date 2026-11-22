
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_answers")]
public class SymptomAnswer
{
    [Key]
    [Column("answer_id")]
    public int AnswerId { get; set; }

    [Required]
    [Column("symptom_id")]
    public int SymptomId { get; set; }

    [Required]
    [Column("question_id")]
    public int QuestionId { get; set; }

    [Column("answer_value")]
    public string? AnswerValue { get; set; }

    [ForeignKey(nameof(SymptomId))]
    public Symptom? Symptom { get; set; }

    [ForeignKey(nameof(QuestionId))]
    public SymptomQuestion? Question { get; set; }
}
