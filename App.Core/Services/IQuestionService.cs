using App.Core.Models;

namespace App.Core.Services;

public class QuestionFilter
{
    public string? SearchText { get; set; }
    public List<string>? Topics { get; set; }
    public int? Difficulty { get; set; }
    public string? Source { get; set; }
    public bool IncludeInactive { get; set; } = false;
}

public interface IQuestionService
{
    Task<List<Question>> GetQuestionsAsync(QuestionFilter filter);
    Task<Question> AddQuestionAsync(Question question);
    Task UpdateQuestionAsync(Question question);
    Task SoftDeleteQuestionAsync(int questionId);
    Task<List<string>> GetAllTopicsAsync();
}
