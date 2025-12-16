namespace PublicSurvey.Application.DTOs;

public class SurveySummaryResponse
{
    public int SurveyId { get; set; }
    public List<QuestionSummary> Questions { get; set; } = new();
}

public class QuestionSummary
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public List<OptionSummary> Options { get; set; } = new();
}

public class OptionSummary
{
    public int OptionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int AnswerCount { get; set; }
}



