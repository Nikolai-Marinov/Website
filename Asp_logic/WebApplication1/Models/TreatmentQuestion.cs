
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("treatment_questions")]
public class TreatmentQuestion
{
    [Key]
    [Column("question_id")]
    public int QuestionId { get; set; }

    
    [Column("treatment_type_id")]
    public int? TreatmentTypeId { get; set; }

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

    [ForeignKey(nameof(TreatmentTypeId))]
    public TreatmentType? TreatmentType { get; set; }

    public ICollection<TreatmentAnswer> Answers { get; set; }
    = new List<TreatmentAnswer>();

}
