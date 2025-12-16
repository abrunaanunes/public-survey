using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicSurvey.Application.DTOs;
using PublicSurvey.Application.Services;
using PublicSurvey.Data;
using PublicSurvey.Domain.Entities;

namespace PublicSurvey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SurveysController : ControllerBase
{
    private readonly ISurveyService _surveyService;
    private readonly AppDbContext _context;
    private readonly ILogger<SurveysController> _logger;

    public SurveysController(ISurveyService surveyService, AppDbContext context, ILogger<SurveysController> logger)
    {
        _surveyService = surveyService;
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CreateSurveyResponse>> CreateSurvey(CreateSurveyRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var response = await _surveyService.CreateSurveyAsync(request);
            return CreatedAtAction(
                nameof(CreateSurvey),
                new { id = response.Id },
                response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error creating survey");
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error saving survey to database");
            return StatusCode(500, "An error occurred while saving the survey.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating survey");
            return StatusCode(500, "An unexpected error occurred.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SurveyResponse>> GetSurvey(int id)
    {
        var survey = await _context.Surveys
            .Include(s => s.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
        {
            return NotFound();
        }

        if (!survey.IsActive)
        {
            return Conflict("Survey is not active.");
        }

        var response = new SurveyResponse
        {
            Id = survey.Id,
            Title = survey.Title,
            IsActive = survey.IsActive,
            Questions = survey.Questions.Select(q => new QuestionResponse
            {
                Id = q.Id,
                Text = q.Text,
                Options = q.Options.Select(o => new OptionResponse
                {
                    Id = o.Id,
                    Text = o.Text
                }).ToList()
            }).ToList()
        };

        return Ok(response);
    }

    [HttpPost("{id}/answers")]
    public async Task<IActionResult> SubmitAnswers(int id, SubmitAnswersRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null || !survey.IsActive)
        {
            return NotFound();
        }

        // Validate that all question IDs and option IDs belong to this survey
        var questionIds = await _context.Questions
            .Where(q => q.SurveyId == id)
            .Select(q => q.Id)
            .ToListAsync();

        var validQuestionOptionPairs = await _context.Options
            .Where(o => questionIds.Contains(o.QuestionId))
            .Select(o => new { o.QuestionId, o.Id })
            .ToListAsync();

        var validPairs = validQuestionOptionPairs
            .Select(p => (p.QuestionId, p.Id))
            .ToHashSet<(int QuestionId, int OptionId)>(new QuestionOptionPairComparer());

        foreach (var answer in request.Answers)
        {
            if (!validPairs.Contains((answer.QuestionId, answer.OptionId)))
            {
                return BadRequest($"Invalid question ID {answer.QuestionId} or option ID {answer.OptionId} for this survey.");
            }
        }

        var answers = request.Answers.Select(a => new Answer
        {
            SurveyId = id,
            QuestionId = a.QuestionId,
            OptionId = a.OptionId,
            CreatedAtUtc = DateTime.UtcNow
        }).ToList();

        _context.Answers.AddRange(answers);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Submitted {Count} answers for survey {SurveyId}", answers.Count, id);

        return Ok();
    }

    [HttpGet("{id}/summary")]
    public async Task<ActionResult<SurveySummaryResponse>> GetSurveySummary(int id)
    {
        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
        {
            return NotFound();
        }

        var summaryData = await _context.Answers
            .Where(a => a.SurveyId == id)
            .GroupBy(a => new { a.QuestionId, a.OptionId })
            .Select(g => new
            {
                g.Key.QuestionId,
                g.Key.OptionId,
                Count = g.Count()
            })
            .ToListAsync();

        var questions = await _context.Questions
            .Where(q => q.SurveyId == id)
            .Include(q => q.Options)
            .ToListAsync();

        var questionSummaries = questions.Select(q => new QuestionSummary
        {
            QuestionId = q.Id,
            QuestionText = q.Text,
            Options = q.Options.Select(o => new OptionSummary
            {
                OptionId = o.Id,
                OptionText = o.Text,
                AnswerCount = summaryData.FirstOrDefault(s => s.QuestionId == q.Id && s.OptionId == o.Id)?.Count ?? 0
            }).ToList()
        }).ToList();

        var response = new SurveySummaryResponse
        {
            SurveyId = id,
            Questions = questionSummaries
        };

        return Ok(response);
    }

    private class QuestionOptionPairComparer : IEqualityComparer<(int QuestionId, int OptionId)>
    {
        public bool Equals((int QuestionId, int OptionId) x, (int QuestionId, int OptionId) y)
        {
            return x.QuestionId == y.QuestionId && x.OptionId == y.OptionId;
        }

        public int GetHashCode((int QuestionId, int OptionId) obj)
        {
            return HashCode.Combine(obj.QuestionId, obj.OptionId);
        }
    }
}

