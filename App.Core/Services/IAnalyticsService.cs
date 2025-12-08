namespace App.Core.Services;

public class TopicStats
{
    public string Topic { get; set; } = default!;
    public int TotalAttempts { get; set; }
    public int Correct { get; set; }
    public int Incorrect => TotalAttempts - Correct;
    public double AccuracyPercent { get; set; }
}

public class DifficultyStats
{
    public int Difficulty { get; set; }
    public int TotalAttempts { get; set; }
    public int Correct { get; set; }
    public double AccuracyPercent { get; set; }
}

public class DailyStats
{
    public DateTime Date { get; set; }
    public int Attempts { get; set; }
    public double AccuracyPercent { get; set; }
}

public interface IAnalyticsService
{
    Task<List<TopicStats>> GetTopicStatsAsync(int userId);
    Task<List<DifficultyStats>> GetDifficultyStatsAsync(int userId);
    Task<List<DailyStats>> GetDailyStatsAsync(int userId, int days);
    Task<List<TopicStats>> GetWeakTopicsAsync(int userId, int minAttempts, int topN);
}
