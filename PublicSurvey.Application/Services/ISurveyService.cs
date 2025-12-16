using PublicSurvey.Application.DTOs;

namespace PublicSurvey.Application.Services;

public interface ISurveyService
{
    Task<CreateSurveyResponse> CreateSurveyAsync(CreateSurveyRequest request, CancellationToken cancellationToken = default);
}





