namespace FinanceTracker.Api.Core.DTOs;

public class ReportSummaryDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Savings => TotalIncome - TotalExpense;
}
