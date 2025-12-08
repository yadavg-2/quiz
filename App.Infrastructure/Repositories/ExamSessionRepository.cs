using App.Core.Interfaces;
using App.Core.Models;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repositories;

public class ExamSessionRepository : IExamSessionRepository
{
    private readonly AppDbContext _db;

    public ExamSessionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ExamSession> AddAsync(ExamSession session)
    {
        _db.ExamSessions.Add(session);
        await _db.SaveChangesAsync();
        return session;
    }

    public async Task<ExamSession?> GetByIdAsync(int id)
    {
        return await _db.ExamSessions.FindAsync(id);
    }

    public async Task UpdateAsync(ExamSession session)
    {
        _db.ExamSessions.Update(session);
        await _db.SaveChangesAsync();
    }
}
