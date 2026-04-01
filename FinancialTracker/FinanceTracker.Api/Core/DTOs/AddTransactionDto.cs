using System.ComponentModel.DataAnnotations;
using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Core.DTOs;

public class AddTransactionDto
{
    [Required]
    public TransactionType Type { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }
}
