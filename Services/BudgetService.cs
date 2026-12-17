using System;
using budget_tracker.models;
using budget_tracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace budget_tracker;

public class BudgetService
{
    private readonly DbService _dbservice;
    private readonly ILogger<BudgetService> _logger;

    public BudgetService(DbService dbService, ILogger<BudgetService> logger)
    {
        _dbservice = dbService;
        _logger = logger;
    }

    public async Task<List<Budget>> GetBudgetByCategoryIDAsync(int categoryId)
    {
        using SqliteConnection con = _dbservice.openConnection();

        string sql = @"SELECT ID, HOUSEHOLD_ID, CATEGORY_ID, NAME, LIMIT
        from BUDGET
        WHERE CATEGORY_ID = @categoryId";

        List<Budget> budget = (await con.QueryAsync<Budget>(sql, new {categoryId})).ToList();

        return budget;
    }

    public async Task<OperationResult> InsertBudgetAsync(Budget budget)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            INSERT INTO BUDGET (HOUSEHOLD_ID, CATEGORY_ID, NAME, "LIMIT")
            VALUES (@HOUSEHOLD_ID, @CATEGORY_ID, @NAME, @LIMIT)
            RETURNING ID;
            """;
        try
        {
            int budgetId = await con.QuerySingleAsync<int>(sql, budget);

            _logger.LogInformation(
                "Created budget {BudgetId} for household {HouseholdId} and category {CategoryId}.",
                budgetId,
                budget.HOUSEHOLD_ID,
                budget.CATEGORY_ID);

            return new OperationResult(true, "Budget created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create budget for household {HouseholdId} and category {CategoryId}.",
                budget.HOUSEHOLD_ID,
                budget.CATEGORY_ID);

            return new OperationResult(
                false,
                "The budget could not be created. Please try again.");
        }

    }

    public async Task<OperationResult> updateBudgetAsync(Budget budget)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            UPDATE BUDGET
            SET CATEGORY_ID = @CATEGORY_ID,
                "LIMIT" = @LIMIT,
                NAME = @NAME
            WHERE ID = @ID;
            """;
        try
        {
            int rowsUpdated = await con.ExecuteAsync(sql, budget);

            if (rowsUpdated == 0)
            {
                _logger.LogWarning(
                    "Could not update budget {BudgetId} because it was not found.",
                    budget.ID);

                return new OperationResult(false, "The budget was not found.");
            }

            _logger.LogInformation("Updated budget {BudgetId}.", budget.ID);
            return new OperationResult(true, "Budget updated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to update budget {BudgetId}.",
                budget.ID);

            return new OperationResult(
                false,
                "The budget could not be updated. Please try again.");
        }
    }
}
