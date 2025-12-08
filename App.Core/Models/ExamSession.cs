namespace App.Core.Models;

public class ExamSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public SessionMode Mode { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    public int? TimeLimitSeconds { get; set; }
    public int TotalQuestions { get; set; }
    public double? ScorePercentage { get; set; }
    public string? TopicFilterJson { get; set; }
    public int? DifficultyFilter { get; set; }
}
