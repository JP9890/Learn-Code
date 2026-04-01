using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Core.Models;
using FinanceTracker.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction> AddAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId, DateTime? startDate = null, DateTime? endDate = null, string? category = null)
    {
        var query = _context.Transactions.Where(t => t.UserId == userId).AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(t => t.Date.Date >= startDate.Value.Date);
        }
        
        if (endDate.HasValue)
        {
            query = query.Where(t => t.Date.Date <= endDate.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(t => t.Category.ToLower() == category.ToLower());
        }

        return await query.ToListAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<decimal> GetTotalExpensesByCategoryAsync(int userId, string category, int year, int month)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId 
                     && t.Type == TransactionType.Expense 
                     && t.Category.ToLower() == category.ToLower() 
                     && t.Date.Year == year 
                     && t.Date.Month == month)
            .SumAsync(t => t.Amount);
    }
}
