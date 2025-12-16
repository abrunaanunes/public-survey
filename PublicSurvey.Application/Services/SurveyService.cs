using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PublicSurvey.Application.DTOs;
using PublicSurvey.Data;
using PublicSurvey.Domain.Entities;

namespace PublicSurvey.Application.Services;

public class SurveyService : ISurveyService
{
    private readonly AppDbContext _context;
    private readonly ILogger<SurveyService> _logger;

    public SurveyService(AppDbContext context, ILogger<SurveyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CreateSurveyResponse> CreateSurveyAsync(CreateSurveyRequest request, CancellationToken cancellationToken = default)
    {
        // Validate that all options have non-empty text
        ValidateRequest(request);

        var survey = new Survey
        {
            Title = request.Title.Trim(),
            IsActive = true,
            Questions = request.Questions.Select(q => new Question
            {
                Text = q.Text.Trim(),
                Options = q.Options.Select(o => new Option
                {
                    Text = o.Trim()
                }).ToList()
            }).ToList()
        };

        _context.Surveys.Add(survey);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Survey created successfully with ID: {SurveyId}", survey.Id);

        return new CreateSurveyResponse { Id = survey.Id };
    }

    private static void ValidateRequest(CreateSurveyRequest request)
    {
        for (int i = 0; i < request.Questions.Count; i++)
        {
            var question = request.Questions[i];
            for (int j = 0; j < question.Options.Count; j++)
            {
                var option = question.Options[j];
                if (string.IsNullOrWhiteSpace(option))
                {
                    throw new ArgumentException(
                        $"Option text cannot be empty or whitespace for question {i + 1}, option {j + 1}.",
                        nameof(request));
                }
                if (option.Length > 200)
                {
                    throw new ArgumentException(
                        $"Option text cannot exceed 200 characters for question {i + 1}, option {j + 1}.",
                        nameof(request));
                }
            }
        }
    }
}





