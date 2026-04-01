using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Core.Interfaces;

public interface IBudgetRepository
{
    Task<Budget> SetBudgetAsync(Budget budget);
    Task<IEnumerable<Budget>> GetByUserIdAsync(int userId);
    Task<Budget?> GetByCategoryAsync(int userId, string category);
}
