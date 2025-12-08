using App.Core.Models;
using App.Core.Services;

namespace App.Core.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetActiveUsersAsync();
    Task<User?> GetByNameAsync(string name);
    Task<User> AddAsync(User user);
    Task UpdateAsync(User user);
}

public interface IQuestionRepository
{
    Task<List<Question>> GetQuestionsAsync(QuestionFilter filter);
    Task<Question?> GetByIdAsync(int id);
    Task<Question?> GetByTextAndTopicAsync(string questionText, string topic);
    Task<Question> AddAsync(Question question);
    Task UpdateAsync(Question question);
}

public interface IExamSessionRepository
{
    Task<ExamSession> AddAsync(ExamSession session);
    Task<ExamSession?> GetByIdAsync(int id);
    Task UpdateAsync(ExamSession session);
}

public interface IQuestionAttemptRepository
{
    Task<QuestionAttempt> AddAsync(QuestionAttempt attempt);
    Task<List<QuestionAttempt>> GetBySessionAsync(int sessionId);
    Task<List<QuestionAttempt>> GetUserAttemptsAsync(int userId);
    Task UpdateAsync(QuestionAttempt attempt);
}
