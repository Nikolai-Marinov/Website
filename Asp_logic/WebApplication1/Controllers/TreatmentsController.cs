
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/treatments")]
[Authorize]
public class TreatmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TreatmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("setup")]
    public async Task<IActionResult> GetTreatmentSetup()
    {
        var types = await _context.TreatmentTypes
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.DisplayOrder)
            .ToListAsync();

        var treatments = await _context.Treatments
            .AsNoTracking()
            .Where(t => t.IsActive)
            .ToListAsync();

        var questions = await _context.TreatmentQuestions
            .AsNoTracking()
            .OrderBy(q => q.DisplayOrder)
            .ToListAsync();

        var commonQuestions = questions
            .Where(q => q.TreatmentTypeId == null)
            .ToList();

        var result = types.Select(type =>
        {
            var treatment = treatments.FirstOrDefault(
                t => t.TreatmentTypeId == type.TreatmentTypeId);

            var categoryQuestions = questions
                .Where(q => q.TreatmentTypeId == type.TreatmentTypeId)
                .Concat(commonQuestions)
                .OrderBy(q => q.TreatmentTypeId == null ? 100 : 0)
                .ThenBy(q => q.DisplayOrder)
                .Select(q => new
                {
                    q.QuestionId,
                    QuestionText = QuestionChoiceCatalog.ForTreatment(q.QuestionId)?.QuestionText ?? q.QuestionText,
                    AnswerType = QuestionChoiceCatalog.ForTreatment(q.QuestionId)?.AnswerType ?? q.AnswerType,
                    Options = QuestionChoiceCatalog.ForTreatment(q.QuestionId)?.Options ?? q.Options,
                    q.DisplayOrder,
                    q.IsRequired
                });

            return new
            {
                type.TreatmentTypeId,
                type.Name,
                TreatmentId = treatment?.TreatmentId,
                Questions = categoryQuestions
            };
        });

        return Ok(result);
    }
}
