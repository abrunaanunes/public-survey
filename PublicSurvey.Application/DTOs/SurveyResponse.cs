namespace PublicSurvey.Application.DTOs;

public class SurveyResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<QuestionResponse> Questions { get; set; } = new();
}

public class QuestionResponse
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public List<OptionResponse> Options { get; set; } = new();
}

public class OptionResponse
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
}



