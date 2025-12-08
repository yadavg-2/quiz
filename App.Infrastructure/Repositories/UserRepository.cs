using App.Core.Interfaces;
using App.Core.Models;
using App.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> GetActiveUsersAsync()
    {
        return await _db.Users.Where(u => u.IsActive).ToListAsync();
    }

    public async Task<User?> GetByNameAsync(string name)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Name == name && u.IsActive);
    }

    public async Task UpdateAsync(User user)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }
}
