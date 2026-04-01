using FinanceTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public ReportsController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    private int GetCurrentUserId() => 1;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] int year, [FromQuery] int month)
    {
        if (year < 2000 || month < 1 || month > 12)
            return BadRequest("Invalid year or month.");

        var userId = GetCurrentUserId();
        var summary = await _transactionService.GetSummaryAsync(userId, year, month);
        return Ok(summary);
    }
}
