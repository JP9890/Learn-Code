using FinanceTracker.Api.Core.DTOs;
using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Services;

public class TransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBudgetRepository _budgetRepository;
    private readonly INotificationAdapter _notificationAdapter;
    private readonly IUserRepository _userRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IBudgetRepository budgetRepository,
        INotificationAdapter notificationAdapter,
        IUserRepository userRepository)
    {
        _transactionRepository = transactionRepository;
        _budgetRepository = budgetRepository;
        _notificationAdapter = notificationAdapter;
        _userRepository = userRepository;
    }

    public async Task<TransactionDto> AddTransactionAsync(int userId, AddTransactionDto dto)
    {
        var transaction = new Transaction
        {
            UserId = userId,
            Amount = dto.Amount,
            Category = dto.Category,
            Date = dto.Date.Date, // Store date-only (no time) to avoid UTC shift issues
            Type = dto.Type
        };

        var savedTransaction = await _transactionRepository.AddAsync(transaction);

        if (savedTransaction.Type == TransactionType.Expense)
        {
            await CheckBudgetAsync(userId, savedTransaction.Category, savedTransaction.Date);
        }

        return MapToDto(savedTransaction);
    }

    public async Task<IEnumerable<TransactionDto>> GetTransactionsAsync(int userId, DateTime? startDate, DateTime? endDate, string? category)
    {
        if (startDate.HasValue) startDate = startDate.Value.ToUniversalTime();
        if (endDate.HasValue) endDate = endDate.Value.ToUniversalTime();

        var transactions = await _transactionRepository.GetByUserIdAsync(userId, startDate, endDate, category);
        return transactions.Select(MapToDto);
    }

    public async Task DeleteTransactionAsync(int id)
    {
        await _transactionRepository.DeleteAsync(id);
    }

    public async Task<ReportSummaryDto> GetSummaryAsync(int userId, int year, int month)
    {
        // Cover the full calendar month: from day 1 at 00:00 to last day at 23:59:59
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate   = startDate.AddMonths(1).AddSeconds(-1); // e.g. March 31 23:59:59

        var transactions = await _transactionRepository.GetByUserIdAsync(userId, startDate, endDate);
        
        var totalIncome  = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var totalExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        return new ReportSummaryDto
        {
            TotalIncome  = totalIncome,
            TotalExpense = totalExpense
        };
    }

    private async Task CheckBudgetAsync(int userId, string category, DateTime date)
    {
        var budget = await _budgetRepository.GetByCategoryAsync(userId, category);
        if (budget == null) return;

        var totalExpenses = await _transactionRepository.GetTotalExpensesByCategoryAsync(userId, category, date.Year, date.Month);

        if (totalExpenses > budget.MonthlyLimit)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var email = user?.Email ?? "unknown@example.com";
            
            await _notificationAdapter.NotifyBudgetExceededAsync(email, category, budget.MonthlyLimit, totalExpenses);
        }
    }

    private static TransactionDto MapToDto(Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Category = transaction.Category,
            Date = transaction.Date,
            Type = transaction.Type.ToString()
        };
    }
}
