namespace FinanceTracker.Api.Core.Interfaces;

/// <summary>
/// Clean connection boundary to any external system (e.g. email, SMS, push notification)
/// </summary>
public interface INotificationAdapter
{
    Task NotifyBudgetExceededAsync(string email, string category, decimal limit, decimal currentSpending);
}
