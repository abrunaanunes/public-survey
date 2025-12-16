using System.ComponentModel.DataAnnotations;

namespace PublicSurvey.Application.DTOs;

public class CreateSurveyRequest
{
    [Required(ErrorMessage = "Survey title is required.")]
    [StringLength(200, ErrorMessage = "Survey title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one question is required.")]
    [MinLength(1, ErrorMessage = "At least one question is required.")]
    public List<CreateQuestionRequest> Questions { get; set; } = new();
}





