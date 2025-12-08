using App.Core.Models;

namespace App.Core.Services;

public interface IUserService
{
    Task<List<User>> GetActiveUsersAsync();
    Task<User> CreateUserAsync(string name, string? pin);
    Task DeactivateUserAsync(int userId);
    Task<User?> AuthenticateAsync(string name, string? pin);
}
