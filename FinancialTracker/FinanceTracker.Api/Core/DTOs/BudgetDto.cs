namespace FinanceTracker.Api.Core.DTOs;

public class BudgetDto
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
}
