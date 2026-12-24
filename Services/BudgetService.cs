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

        string sql = @"SELECT ID, CATEGORY_ID, NAME, LIMIT
        from BUDGET
        WHERE CATEGORY_ID = @categoryId";

        List<Budget> budget = (await con.QueryAsync<Budget>(sql, new {categoryId})).AsList();

        return budget;
    }

    public async Task<OperationResult> InsertBudgetAsync(Budget budget)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            INSERT INTO BUDGET ( CATEGORY_ID, NAME, "LIMIT")
            VALUES (@CATEGORY_ID, @NAME, @LIMIT)
            RETURNING ID;
            """;
        try
        {
            int budgetId = await con.QuerySingleAsync<int>(sql, budget);

            _logger.LogInformation(
                "Created budget {BudgetId} for category {CategoryId}.",
                budgetId,
                budget.CATEGORY_ID);

            return new OperationResult(
                true,
                "Budget created successfully.",
                StatusCode: 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create budget for {CategoryId}.",
                budget.CATEGORY_ID);

            return new OperationResult(
                false,
                "The budget could not be created. Please try again.",
                StatusCode: 500);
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

                return new OperationResult(
                    false,
                    "The budget was not found.",
                    StatusCode: 404);
            }

            _logger.LogInformation("Updated budget {BudgetId}.", budget.ID);
            return new OperationResult(
                true,
                "Budget updated successfully.",
                StatusCode: 200);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to update budget {BudgetId}.",
                budget.ID);

            return new OperationResult(
                false,
                "The budget could not be updated. Please try again.",
                StatusCode: 500);
        }
    }
}
