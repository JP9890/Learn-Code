using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Core.Interfaces;

public interface IUserRepository
{
    Task<User> CreateAsync(User user);
    Task<User?> GetByIdAsync(int id);
    // Needed to mock a "logged in" context
    Task<User?> GetDefaultUserAsync();
}
