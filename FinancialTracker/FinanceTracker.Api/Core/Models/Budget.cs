namespace FinanceTracker.Api.Core.Models;

public class Budget
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
}
