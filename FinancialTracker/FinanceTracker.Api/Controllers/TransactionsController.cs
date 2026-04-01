using FinanceTracker.Api.Core.DTOs;
using FinanceTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionsController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    private int GetCurrentUserId() => 1;

    [HttpPost]
    public async Task<IActionResult> AddTransaction([FromBody] AddTransactionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetCurrentUserId();
        var transaction = await _transactionService.AddTransactionAsync(userId, dto);
        
        return CreatedAtAction(nameof(GetTransactions), new { id = transaction.Id }, transaction);
    }

    [HttpGet]
    public async Task<IActionResult> GetTransactions([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? category)
    {
        var userId = GetCurrentUserId();
        var transactions = await _transactionService.GetTransactionsAsync(userId, startDate, endDate, category);
        
        return Ok(transactions);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        await _transactionService.DeleteTransactionAsync(id);
        return NoContent();
    }
}
