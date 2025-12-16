using System.ComponentModel.DataAnnotations;

namespace PublicSurvey.Application.DTOs;

public class SubmitAnswersRequest
{
    [Required(ErrorMessage = "At least one answer is required.")]
    [MinLength(1, ErrorMessage = "At least one answer is required.")]
    public List<AnswerRequest> Answers { get; set; } = new();
}

public class AnswerRequest
{
    [Required(ErrorMessage = "Question ID is required.")]
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Option ID is required.")]
    public int OptionId { get; set; }
}



