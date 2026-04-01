using FinanceTracker.Api.Core.DTOs;
using FinanceTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly BudgetService _budgetService;

    public BudgetsController(BudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    private int GetCurrentUserId() => 1;

    [HttpPost]
    public async Task<IActionResult> SetBudget([FromBody] SetBudgetDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetCurrentUserId();
        var budget = await _budgetService.SetBudgetAsync(userId, dto);
        return Ok(budget);
    }

    [HttpGet]
    public async Task<IActionResult> GetBudgets()
    {
        var userId = GetCurrentUserId();
        var budgets = await _budgetService.GetBudgetsAsync(userId);
        return Ok(budgets);
    }
}
