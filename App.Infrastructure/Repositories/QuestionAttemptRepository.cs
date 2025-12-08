using App.Core.Interfaces;
using App.Core.Models;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repositories;

public class QuestionAttemptRepository : IQuestionAttemptRepository
{
    private readonly AppDbContext _db;

    public QuestionAttemptRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<QuestionAttempt> AddAsync(QuestionAttempt attempt)
    {
        _db.QuestionAttempts.Add(attempt);
        await _db.SaveChangesAsync();
        return attempt;
    }

    public async Task<List<QuestionAttempt>> GetBySessionAsync(int sessionId)
    {
        return await _db.QuestionAttempts.Where(q => q.SessionId == sessionId).ToListAsync();
    }

    public async Task<List<QuestionAttempt>> GetUserAttemptsAsync(int userId)
    {
        return await _db.QuestionAttempts.Where(q => q.UserId == userId).ToListAsync();
    }

    public async Task UpdateAsync(QuestionAttempt attempt)
    {
        _db.QuestionAttempts.Update(attempt);
        await _db.SaveChangesAsync();
    }
}
