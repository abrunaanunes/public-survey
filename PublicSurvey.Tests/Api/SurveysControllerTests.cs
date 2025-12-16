using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PublicSurvey.Application.DTOs;
using PublicSurvey.Data;
using PublicSurvey.Api;
using Xunit;

namespace PublicSurvey.Tests.Api;

public class SurveysControllerTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly AppDbContext _context;

    public SurveysControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove o DbContext real
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Adiciona DbContext em memória para testes
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                });
            });
        });

        _client = _factory.CreateClient();

        // Obter contexto para setup de dados
        var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        // Garantir que o banco seja criado
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task CreateSurvey_ValidRequest_ReturnsCreated()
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
                    Options = new List<string> { "Option 1", "Option 2" }
                }
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/surveys", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<CreateSurveyResponse>();
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task GetSurvey_NonExistentId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/surveys/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetSurvey_ValidId_ReturnsSurvey()
    {
        // Arrange - criar survey através da API para garantir mesmo contexto
        var createRequest = new CreateSurveyRequest
        {
            Title = "Test Survey",
            Questions = new List<CreateQuestionRequest>
            {
                new CreateQuestionRequest
                {
                    Text = "Test Question",
                    Options = new List<string> { "Option 1" }
                }
            }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/surveys", createRequest);
        var createResult = await createResponse.Content.ReadFromJsonAsync<CreateSurveyResponse>();
        Assert.NotNull(createResult);

        // Act
        var response = await _client.GetAsync($"/api/surveys/{createResult.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<SurveyResponse>();
        Assert.NotNull(result);
        Assert.Equal("Test Survey", result.Title);
        Assert.Single(result.Questions);
    }

    public void Dispose()
    {
        _context?.Dispose();
        _client?.Dispose();
    }
}

