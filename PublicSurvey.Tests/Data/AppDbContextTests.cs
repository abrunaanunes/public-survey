using Microsoft.EntityFrameworkCore;
using PublicSurvey.Data;
using PublicSurvey.Domain.Entities;
using Xunit;

namespace PublicSurvey.Tests.Data;

public class AppDbContextTests : IDisposable
{
    private readonly AppDbContext _context;

    public AppDbContextTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
    }

    [Fact]
    public async Task SaveChangesAsync_SurveyWithQuestionsAndOptions_SavesCorrectly()
    {
        // Arrange
        var survey = new Survey
        {
            Title = "Test Survey",
            IsActive = true,
            Questions = new List<Question>
            {
                new Question
                {
                    Text = "Question 1",
                    Options = new List<Option>
                    {
                        new Option { Text = "Option 1" },
                        new Option { Text = "Option 2" }
                    }
                }
            }
        };

        // Act
        _context.Surveys.Add(survey);
        await _context.SaveChangesAsync();

        // Assert
        var savedSurvey = await _context.Surveys
            .Include(s => s.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == survey.Id);

        Assert.NotNull(savedSurvey);
        Assert.Equal("Test Survey", savedSurvey.Title);
        Assert.Single(savedSurvey.Questions);
        Assert.Equal(2, savedSurvey.Questions[0].Options.Count);
    }

    [Fact]
    public async Task DeleteSurvey_CascadeDeletesQuestionsAndOptions()
    {
        // Arrange
        var survey = new Survey
        {
            Title = "Test Survey",
            Questions = new List<Question>
            {
                new Question
                {
                    Text = "Question 1",
                    Options = new List<Option>
                    {
                        new Option { Text = "Option 1" }
                    }
                }
            }
        };

        _context.Surveys.Add(survey);
        await _context.SaveChangesAsync();

        var questionId = survey.Questions[0].Id;
        var optionId = survey.Questions[0].Options[0].Id;

        // Act
        _context.Surveys.Remove(survey);
        await _context.SaveChangesAsync();

        // Assert
        var deletedQuestion = await _context.Questions.FindAsync(questionId);
        var deletedOption = await _context.Options.FindAsync(optionId);

        Assert.Null(deletedQuestion);
        Assert.Null(deletedOption);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

