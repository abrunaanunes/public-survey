using System.Text;
using System.Text.Json;
using PublicSurvey.Application.DTOs;

namespace PublicSurvey.Web.Services;

public class SurveyApiService : ISurveyApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SurveyApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public SurveyApiService(HttpClient httpClient, ILogger<SurveyApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<CreateSurveyResponse?> CreateSurveyAsync(CreateSurveyRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/surveys", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CreateSurveyResponse>(responseContent, _jsonOptions);
            }

            _logger.LogWarning("Failed to create survey. Status: {Status}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating survey");
            return null;
        }
    }

    public async Task<SurveyResponse?> GetSurveyAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/surveys/{id}");

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<SurveyResponse>(responseContent, _jsonOptions);
            }

            _logger.LogWarning("Failed to get survey {Id}. Status: {Status}", id, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting survey {Id}", id);
            return null;
        }
    }

    public async Task<bool> SubmitAnswersAsync(int surveyId, SubmitAnswersRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"/api/surveys/{surveyId}/answers", content);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            _logger.LogWarning("Failed to submit answers for survey {Id}. Status: {Status}", surveyId, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting answers for survey {Id}", surveyId);
            return false;
        }
    }

    public async Task<SurveySummaryResponse?> GetSurveySummaryAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/surveys/{id}/summary");

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<SurveySummaryResponse>(responseContent, _jsonOptions);
            }

            _logger.LogWarning("Failed to get survey summary {Id}. Status: {Status}", id, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting survey summary {Id}", id);
            return null;
        }
    }
}

