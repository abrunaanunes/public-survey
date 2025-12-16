namespace PublicSurvey.Domain.Entities;

public class Question
{
    public int Id { get; set; }

    public int SurveyId { get; set; }
    public Survey? Survey { get; set; }

    public string Text { get; set; } = string.Empty;

    public List<Option> Options { get; set; } = new();
}
