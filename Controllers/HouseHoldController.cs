using budget_tracker.models;
using Microsoft.AspNetCore.Mvc;

namespace budget_tracker;

[Route("api/[controller]")]
[ApiController]
public class HouseHoldController : ControllerBase
{
    private readonly HouseHoldService _houseHoldService;
    private readonly CategoryService _categoryService;
    private readonly BudgetService _budgetService;
    private readonly ExpenseService _expenseService;

    public HouseHoldController(
        HouseHoldService houseHoldService,
        CategoryService categoryService,
        BudgetService budgetService,
        ExpenseService expenseService)
    {
        _houseHoldService = houseHoldService;
        _categoryService = categoryService;
        _budgetService = budgetService;
        _expenseService = expenseService;
    }

    [HttpGet("/House")]
    public async Task<ActionResult<HouseHold>> GetHouse(int householdId)
    {
        var household = await _houseHoldService.getHouseHold(householdId);

        return household is null ? NotFound() : Ok(household);
    }

    [HttpPost("/House")]
    public async Task<ActionResult<int>> PostHouse(string name)
    {
        var householdId = await _houseHoldService.InsertHousehold(name);

        return Ok(householdId);
    }

    [HttpGet("/Categories")]
    public async Task<ActionResult<List<Category>>> GetCategories(int householdId)
    {
        var categories = await _categoryService.GetCategories(householdId);

        return Ok(categories);
    }

    [HttpPost("/Category")]
    public async Task<ActionResult<int>> PostCategory(Category category)
    {
        var categoryId = await _categoryService.InsertCategory(category);

        return Ok(categoryId);
    }

    [HttpGet("/Budgets")]
    public async Task<ActionResult<List<Budget>>> GetBudgets(int categoryId)
    {
        var budgets = await _budgetService.GetBudgetByCategoryIDAsync(categoryId);

        return Ok(budgets);
    }

    [HttpPost("/Budget")]
    public async Task<IActionResult> PostBudget(Budget budget)
    {
        var result = await _budgetService.InsertBudgetAsync(budget);

        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("/Budget")]
    public async Task<IActionResult> UpdateBudget(Budget budget)
    {
        var result = await _budgetService.updateBudgetAsync(budget);

        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("/Expenses")]
    public async Task<ActionResult<List<Expense>>> GetExpenses(int categoryId)
    {
        var expenses = await _expenseService.GetExpenseByCategoryIDAsync(categoryId);

        return Ok(expenses);
    }

    [HttpPost("/Expense")]
    public async Task<IActionResult> PostExpense(Expense expense)
    {
        var result = await _expenseService.InsertExpenseAsync(expense);

        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("/Expense")]
    public async Task<IActionResult> UpdateExpense(Expense expense)
    {
        var result = await _expenseService.updateExpenseAsync(expense);

        return StatusCode(result.StatusCode, result);
    }
}
