using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Core.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction> AddAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId, DateTime? startDate = null, DateTime? endDate = null, string? category = null);
    Task DeleteAsync(int id);
    Task<decimal> GetTotalExpensesByCategoryAsync(int userId, string category, int year, int month);
}
