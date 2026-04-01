using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Core.Models;
using FinanceTracker.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Infrastructure.Repositories;

public class BudgetRepository : IBudgetRepository
{
    private readonly AppDbContext _context;

    public BudgetRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Budget> SetBudgetAsync(Budget budget)
    {
        var existingBudget = await GetByCategoryAsync(budget.UserId, budget.Category);
        if (existingBudget != null)
        {
            existingBudget.MonthlyLimit = budget.MonthlyLimit;
        }
        else
        {
            _context.Budgets.Add(budget);
        }
        
        await _context.SaveChangesAsync();
        return budget;
    }

    public async Task<IEnumerable<Budget>> GetByUserIdAsync(int userId)
    {
        return await _context.Budgets.Where(b => b.UserId == userId).ToListAsync();
    }

    public async Task<Budget?> GetByCategoryAsync(int userId, string category)
    {
        return await _context.Budgets
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Category.ToLower() == category.ToLower());
    }
}
