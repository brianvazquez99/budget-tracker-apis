using budget_tracker.models;
using budget_tracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace budget_tracker;

public class ExpenseService
{
    private readonly DbService _dbservice;
    private readonly ILogger<ExpenseService> _logger;

    public ExpenseService(DbService dbService, ILogger<ExpenseService> logger)
    {
        _dbservice = dbService;
        _logger = logger;
    }

    public async Task<List<Expense>> GetExpenseByCategoryIDAsync(int categoryId)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            SELECT ID, CATEGORY_ID, AMOUNT, DESCRIPTION, DATE
            FROM EXPENSE
            WHERE CATEGORY_ID = @categoryId;
            """;

        return (await con.QueryAsync<Expense>(sql, new { categoryId })).AsList();
    }

    public async Task<OperationResult> InsertExpenseAsync(Expense expense)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            INSERT INTO EXPENSE (CATEGORY_ID, AMOUNT, DESCRIPTION, DATE)
            VALUES (@CATEGORY_ID, @AMOUNT, @DESCRIPTION, @DATE)
            RETURNING ID;
            """;

        try
        {
            int expenseId = await con.QuerySingleAsync<int>(sql, expense);

            _logger.LogInformation(
                "Created expense {ExpenseId} for category {CategoryId}.",
                expenseId,
                expense.CATEGORY_ID);

            return new OperationResult(true, "Expense created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create expense for category {CategoryId}.",
                expense.CATEGORY_ID);

            return new OperationResult(false, "The expense could not be created. Please try again.");
        }
    }

    public async Task<OperationResult> updateExpenseAsync(Expense expense)
    {
        using SqliteConnection con = _dbservice.openConnection();

        const string sql = """
            UPDATE EXPENSE
            SET CATEGORY_ID = @CATEGORY_ID,
                AMOUNT = @AMOUNT,
                DESCRIPTION = @DESCRIPTION,
                DATE = @DATE
            WHERE ID = @ID;
            """;

        try
        {
            int rowsUpdated = await con.ExecuteAsync(sql, expense);

            if (rowsUpdated == 0)
            {
                _logger.LogWarning("Could not update expense {ExpenseId} because it was not found.", expense.ID);
                return new OperationResult(false, "The expense was not found.");
            }

            _logger.LogInformation("Updated expense {ExpenseId}.", expense.ID);
            return new OperationResult(true, "Expense updated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update expense {ExpenseId}.", expense.ID);
            return new OperationResult(false, "The expense could not be updated. Please try again.");
        }
    }
}
