using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PublicSurvey.Application.DTOs;
using PublicSurvey.Application.Services;
using PublicSurvey.Data;
using Moq;
using Xunit;

namespace PublicSurvey.Tests.Application;

public class SurveyServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly SurveyService _service;

    public SurveyServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        
        var loggerMock = new Mock<ILogger<SurveyService>>();
        _service = new SurveyService(_context, loggerMock.Object);
    }

    [Fact]
    public async Task CreateSurveyAsync_ValidRequest_ReturnsResponseWithId()
    {
        // Arrange
        var request = new CreateSurveyRequest
        {
            Title = "Test Survey",
            Questions = new List<CreateQuestionRequest>
            {
                new CreateQuestionRequest
                {
                    Text = "What is your favorite color?",
                    Options = new List<string> { "Red", "Blue", "Green" }
                }
            }
        };

        // Act
        var result = await _service.CreateSurveyAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        
        var survey = await _context.Surveys
            .Include(s => s.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == result.Id);
        
        Assert.NotNull(survey);
        Assert.Equal("Test Survey", survey.Title);
        Assert.Single(survey.Questions);
        Assert.Equal(3, survey.Questions[0].Options.Count);
    }

    [Fact]
    public async Task CreateSurveyAsync_EmptyOptionText_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateSurveyRequest
        {
            Title = "Test Survey",
            Questions = new List<CreateQuestionRequest>
            {
                new CreateQuestionRequest
                {
                    Text = "Test Question",
                    Options = new List<string> { "Option 1", "", "Option 3" }
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateSurveyAsync(request));
    }

    [Fact]
    public async Task CreateSurveyAsync_OptionTextTooLong_ThrowsArgumentException()
    {
        // Arrange
        var longText = new string('A', 201); // 201 characters
        var request = new CreateSurveyRequest
        {
            Title = "Test Survey",
            Questions = new List<CreateQuestionRequest>
            {
                new CreateQuestionRequest
                {
                    Text = "Test Question",
                    Options = new List<string> { "Option 1", longText }
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateSurveyAsync(request));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
