using FinanceTracker.Api.Core.DTOs;
using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Services;

public class BudgetService
{
    private readonly IBudgetRepository _budgetRepository;

    public BudgetService(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetDto> SetBudgetAsync(int userId, SetBudgetDto dto)
    {
        var budget = new Budget
        {
            UserId = userId,
            Category = dto.Category,
            MonthlyLimit = dto.MonthlyLimit
        };

        var savedBudget = await _budgetRepository.SetBudgetAsync(budget);
        
        return new BudgetDto
        {
            Id = savedBudget.Id,
            Category = savedBudget.Category,
            MonthlyLimit = savedBudget.MonthlyLimit
        };
    }

    public async Task<IEnumerable<BudgetDto>> GetBudgetsAsync(int userId)
    {
        var budgets = await _budgetRepository.GetByUserIdAsync(userId);
        return budgets.Select(b => new BudgetDto
        {
            Id = b.Id,
            Category = b.Category,
            MonthlyLimit = b.MonthlyLimit
        });
    }
}
