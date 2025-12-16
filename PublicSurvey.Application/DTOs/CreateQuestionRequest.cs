using System.ComponentModel.DataAnnotations;

namespace PublicSurvey.Application.DTOs;

public class CreateQuestionRequest
{
    [Required(ErrorMessage = "Question text is required.")]
    [StringLength(500, ErrorMessage = "Question text cannot exceed 500 characters.")]
    public string Text { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one option is required.")]
    [MinLength(2, ErrorMessage = "At least 2 options are required for a multiple choice question.")]
    public List<string> Options { get; set; } = new();
}





