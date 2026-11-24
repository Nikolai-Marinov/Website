
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/symptom-reports")]
[Authorize]
public class SymptomReportsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SymptomReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SaveReport(
        [FromBody] SaveSymptomReportRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (request.BabyId <= 0 || request.Symptoms == null ||
            request.Symptoms.Count == 0)
        {
            return BadRequest(new
            {
                message = "A baby and at least one symptom are required."
            });
        }

        if (request.Symptoms.Any(s => s.SymptomTypeId <= 0) ||
            request.Symptoms.Select(s => s.SymptomTypeId).Distinct().Count()
                != request.Symptoms.Count)
        {
            return BadRequest(new
            {
                message = "The symptom selection is invalid."
            });
        }

        // Make sure this baby belongs to the logged-in parent.
        var babyExists = User.IsInRole("Admin") || await _context.Babies.AnyAsync(b =>
            b.BabyId == request.BabyId && b.ParentId == userId);

        if (!babyExists)
            return NotFound(new { message = "Baby not found." });

        var typeIds = request.Symptoms
            .Select(s => s.SymptomTypeId)
            .ToList();

        var symptomTypes = await _context.SymptomTypes
            .Where(t => typeIds.Contains(t.SymptomTypeId) && t.IsActive)
            .Include(t => t.Questions)
            .ToListAsync();

        if (symptomTypes.Count != typeIds.Count)
        {
            return BadRequest(new
            {
                message = "One or more selected symptoms are invalid."
            });
        }

        var typesById = symptomTypes.ToDictionary(t => t.SymptomTypeId);

        // Validate answers before saving anything.
        foreach (var item in request.Symptoms)
        {
            var type = typesById[item.SymptomTypeId];

            if (item.Answers == null)
                return BadRequest(new { message = "Invalid answers." });

            if (item.Answers.Select(a => a.QuestionId).Distinct().Count()
                != item.Answers.Count)
            {
                return BadRequest(new
                {
                    message = "A question has been answered more than once."
                });
            }

            var questionsById = type.Questions
                .ToDictionary(q => q.QuestionId);

            foreach (var answer in item.Answers)
            {
                if (!questionsById.ContainsKey(answer.QuestionId))
                {
                    return BadRequest(new
                    {
                        message = "An answer does not belong to its symptom."
                    });
                }
            }

            foreach (var question in type.Questions.Where(q => q.IsRequired))
            {
                var answer = item.Answers.FirstOrDefault(a =>
                    a.QuestionId == question.QuestionId);

                if (answer == null ||
                    string.IsNullOrWhiteSpace(answer.AnswerValue))
                {
                    return BadRequest(new
                    {
                        message = $"Please answer: {question.QuestionText}"
                    });
                }
            }

            foreach (var answer in item.Answers)
            {
                var question = questionsById[answer.QuestionId];

                if (string.IsNullOrWhiteSpace(answer.AnswerValue))
                    continue;

                if ((question.AnswerType == "dropdown" ||
                     question.AnswerType == "radio") &&
                    !question.Options.Contains(answer.AnswerValue))
                {
                    return BadRequest(new
                    {
                        message = $"Invalid answer for: {question.QuestionText}"
                    });
                }
            }
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var savedIds = new List<int>();

            foreach (var item in request.Symptoms)
            {
                var type = typesById[item.SymptomTypeId];

                var symptom = new Symptom
                {
                    BabyId = request.BabyId,
                    SymptomTypeId = type.SymptomTypeId,
                    SymptomName = type.Name,
                    Date = DateTime.UtcNow,
                    Description = item.Description
                };

                _context.Symptoms.Add(symptom);
                await _context.SaveChangesAsync();

                savedIds.Add(symptom.SymptomId);

                foreach (var answer in item.Answers)
                {
                    if (string.IsNullOrWhiteSpace(answer.AnswerValue))
                        continue;

                    _context.SymptomAnswers.Add(new SymptomAnswer
                    {
                        SymptomId = symptom.SymptomId,
                        QuestionId = answer.QuestionId,
                        AnswerValue = answer.AnswerValue
                    });
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Symptom report saved successfully.",
                symptomIds = savedIds
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
