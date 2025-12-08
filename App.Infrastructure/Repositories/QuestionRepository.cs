using App.Core.Interfaces;
using App.Core.Models;
using App.Core.Services;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _db;

    public QuestionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Question> AddAsync(Question question)
    {
        _db.Questions.Add(question);
        await _db.SaveChangesAsync();
        return question;
    }

    public async Task<Question?> GetByIdAsync(int id)
    {
        return await _db.Questions.FindAsync(id);
    }

    public async Task<Question?> GetByTextAndTopicAsync(string questionText, string topic)
    {
        return await _db.Questions.FirstOrDefaultAsync(q => q.QuestionText == questionText && q.Topic == topic);
    }

    public async Task<List<Question>> GetQuestionsAsync(QuestionFilter filter)
    {
        IQueryable<Question> query = _db.Questions;

        if (!filter.IncludeInactive)
        {
            query = query.Where(q => q.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            query = query.Where(q => EF.Functions.Like(q.QuestionText, $"%{filter.SearchText}%"));
        }

        if (filter.Topics is { Count: > 0 })
        {
            query = query.Where(q => filter.Topics.Contains(q.Topic));
        }

        if (filter.Difficulty.HasValue)
        {
            query = query.Where(q => q.Difficulty == filter.Difficulty.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Source))
        {
            query = query.Where(q => q.Source == filter.Source);
        }

        return await query.ToListAsync();
    }

    public async Task UpdateAsync(Question question)
    {
        question.LastUpdatedAt = DateTime.UtcNow;
        _db.Questions.Update(question);
        await _db.SaveChangesAsync();
    }
}
