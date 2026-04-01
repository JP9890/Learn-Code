using FinanceTracker.Api.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Api.Infrastructure.Adapters;

public class EmailNotificationAdapter : INotificationAdapter
{
    private readonly ILogger<EmailNotificationAdapter> _logger;

    public EmailNotificationAdapter(ILogger<EmailNotificationAdapter> logger)
    {
        _logger = logger;
    }

    public Task NotifyBudgetExceededAsync(string email, string category, decimal limit, decimal currentSpending)
    {
        // Demonstrating an External Boundary Adapter
        _logger.LogWarning("ALERT: Notification sent to {Email}. Budget exceeded for {Category}! Limit: {Limit:C}, Current Spending: {CurrentSpending:C}", 
            email, category, limit, currentSpending);
            
        return Task.CompletedTask;
    }
}
