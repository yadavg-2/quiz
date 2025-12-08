using App.Core.Models;

namespace App.Core.Services;

public enum SessionMode
{
    Exam,
    Practice
}

public class SessionCreationOptions
{
    public int UserId { get; set; }
    public SessionMode Mode { get; set; }
    public List<string>? Topics { get; set; }
    public int? Difficulty { get; set; }
    public int NumberOfQuestions { get; set; }
    public int? TimeLimitSeconds { get; set; }
    public bool OnlyWrongQuestions { get; set; }
    public TimeSpan? WrongQuestionsLookback { get; set; }
}

public class SessionResultDto
{
    public int SessionId { get; set; }
    public int TotalQuestions { get; set; }
    public int Attempted { get; set; }
    public int Correct { get; set; }
    public int Incorrect { get; set; }
    public double ScorePercentage { get; set; }

    public List<TopicBreakdownDto> TopicBreakdown { get; set; } = new();
}

public class TopicBreakdownDto
{
    public string Topic { get; set; } = default!;
    public int Total { get; set; }
    public int Correct { get; set; }
    public int Incorrect { get; set; }
    public double AccuracyPercent { get; set; }
}

public interface IExamService
{
    Task<ExamSession> CreateSessionAsync(SessionCreationOptions options);
    Task<Question> GetCurrentQuestionAsync(int sessionId, int questionIndex);
    Task SaveAnswerAsync(
        int sessionId,
        int questionId,
        string? answer,
        bool markedForReview,
        int timeTakenSeconds);
    Task CompleteSessionAsync(int sessionId);
    Task<SessionResultDto> GetSessionResultAsync(int sessionId);
}
