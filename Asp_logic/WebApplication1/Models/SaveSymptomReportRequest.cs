
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class SaveSymptomReportRequest
{
    [Required]
    public int BabyId { get; set; }

    [Required]
    public List<SaveSymptomItemRequest> Symptoms { get; set; } = new();
}

public class SaveSymptomItemRequest
{
    [Required]
    public int SymptomTypeId { get; set; }

    public string? Description { get; set; }

    public List<SaveSymptomAnswerRequest> Answers { get; set; } = new();
}

public class SaveSymptomAnswerRequest
{
    [Required]
    public int QuestionId { get; set; }

    public string? AnswerValue { get; set; }
}
