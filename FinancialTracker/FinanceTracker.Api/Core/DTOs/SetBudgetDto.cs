using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Api.Core.DTOs;

public class SetBudgetDto
{
    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Monthly Limit must be greater than zero.")]
    public decimal MonthlyLimit { get; set; }
}
