using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/symptom-types")]
public class SymptomTypesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SymptomTypesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSymptomTypes()
    {
        var symptomTypes = await _context.SymptomTypes
            .AsNoTracking()
            .Include(st => st.Questions)
            .Where(st => st.IsActive)
            .OrderBy(st => st.DisplayOrder)
            .ToListAsync();

        var result = symptomTypes.Select(st => new
        {
            symptomTypeId = st.SymptomTypeId,
            name = st.Name,
            description = st.Description,
            isMandatory = st.IsMandatory,
            displayOrder = st.DisplayOrder,
            questions = st.Questions
                .OrderBy(q => q.DisplayOrder)
                .Select(q =>
                {
                    var choices = QuestionChoiceCatalog.ForSymptom(q.QuestionId);
                    return new
                    {
                        questionId = q.QuestionId,
                        questionText = choices?.QuestionText ?? q.QuestionText,
                        answerType = choices?.AnswerType ?? q.AnswerType,
                        options = choices?.Options ?? q.Options,
                        displayOrder = q.DisplayOrder,
                        isRequired = q.IsRequired
                    };
                }).ToList()
        });

        return Ok(result);
    }
}
