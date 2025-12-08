namespace App.Core.Models;

public class Question
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string CorrectOption { get; set; } = string.Empty;
    public string Topic { get; set; } = "General";
    public string? Subtopic { get; set; }
    public int Difficulty { get; set; }
    public string? Explanation { get; set; }
    public string? Tags { get; set; }
    public string? Source { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
