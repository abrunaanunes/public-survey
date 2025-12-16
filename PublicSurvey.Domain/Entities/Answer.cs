namespace PublicSurvey.Domain.Entities;

public class Answer
{
    public int Id { get; set; }

    public int SurveyId { get; set; }
    public int QuestionId { get; set; }
    public int OptionId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
