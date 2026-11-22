using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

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
            .Where(st => st.IsActive)
            .OrderBy(st => st.DisplayOrder)
            .Select(st => new
            {
                symptomTypeId = st.SymptomTypeId,
                name = st.Name,
                description = st.Description,
                isMandatory = st.IsMandatory,
                displayOrder = st.DisplayOrder,

                questions = st.Questions
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new
                    {
                        questionId = q.QuestionId,
                        questionText = q.QuestionText,
                        answerType = q.AnswerType,
                        options = q.Options,
                        displayOrder = q.DisplayOrder,
                        isRequired = q.IsRequired
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(symptomTypes);
    }
}
