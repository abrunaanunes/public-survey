namespace PublicSurvey.Domain.Entities;

public class Survey
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public List<Question> Questions { get; set; } = new();
}