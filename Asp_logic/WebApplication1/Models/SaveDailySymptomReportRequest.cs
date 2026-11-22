
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Models;

public class SaveDailySymptomReportRequest
{
    [Required]
    public int BabyId { get; set; }

    [Required]
    public List<SaveDailySymptomItemRequest> Symptoms { get; set; } = new();
}

public class SaveDailySymptomItemRequest
{
    [Required]
    public int SymptomTypeId { get; set; }

    public string? Description { get; set; }

    public List<SaveDailySymptomAnswerRequest> Answers { get; set; } = new();

    public List<IFormFile> Files { get; set; } = new();
}

public class SaveDailySymptomAnswerRequest
{
    [Required]
    public int QuestionId { get; set; }

    public string? AnswerValue { get; set; }
}
