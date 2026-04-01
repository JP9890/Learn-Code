namespace FinanceTracker.Api.Core.Models;

public enum TransactionType
{
    Income,
    Expense
}

public class Transaction
{
    public int Id { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Financial category, e.g., "Groceries", "Salary"
    /// </summary>
    public string Category { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
}
