namespace App.Core.Models;

public class QuestionAttempt
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int UserId { get; set; }
    public int QuestionId { get; set; }
    public string? AnswerGiven { get; set; }
    public bool IsCorrect { get; set; }
    public int TimeTakenSec { get; set; }
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
    public bool MarkedForReview { get; set; }
}
