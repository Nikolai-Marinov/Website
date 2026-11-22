
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("symptom_questions")]
public class SymptomQuestion
{
    [Key]
    [Column("question_id")]
    public int QuestionId { get; set; }

    [Required]
    [Column("symptom_type_id")]
    public int SymptomTypeId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("question_text")]
    public string QuestionText { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("answer_type")]
    public string AnswerType { get; set; } = "text";

    [Column("options")]
    public string[] Options { get; set; } = [];

    [Column("display_order")]
    public int DisplayOrder { get; set; }

    [Column("is_required")]
    public bool IsRequired { get; set; } = false;

    [ForeignKey(nameof(SymptomTypeId))]
    public SymptomType? SymptomType { get; set; }

    public ICollection<SymptomAnswer> Answers { get; set; }
    = new List<SymptomAnswer>();
}
