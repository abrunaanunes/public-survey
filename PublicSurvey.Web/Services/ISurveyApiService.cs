using PublicSurvey.Application.DTOs;

namespace PublicSurvey.Web.Services;

public interface ISurveyApiService
{
    Task<CreateSurveyResponse?> CreateSurveyAsync(CreateSurveyRequest request);
    Task<SurveyResponse?> GetSurveyAsync(int id);
    Task<bool> SubmitAnswersAsync(int surveyId, SubmitAnswersRequest request);
    Task<SurveySummaryResponse?> GetSurveySummaryAsync(int id);
}

