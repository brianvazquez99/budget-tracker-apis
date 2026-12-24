using System;
using budget_tracker.models;
using budget_tracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace budget_tracker;

public class CategoryService
{

    private readonly DbService _dbservice;

    public CategoryService(DbService dbservice)
    {
        _dbservice = dbservice;
    }

    public async Task<List<Category>> GetCategories(int householdId)
    {
        using SqliteConnection con =_dbservice.openConnection();

        string sql = "SELECT ID, NAME from CATEGORY where HOUSEHOLD_ID = @householdId";

        List<Category> categories = (await con.QueryAsync<Category>(sql, new {householdId})).AsList();

        return categories;
    }

    public async Task<int> InsertCategory(Category category)
    {
        using SqliteConnection con = _dbservice.openConnection();

        string sql = """
        INSERT INTO CATEGORY (HOUSEHOLD_ID, NAME)
        VALUES(@HOUSEHOLD_ID, @NAME)
        RETURNING ID
        """;

        int insertedCategory = await con.QuerySingleAsync<int>(sql, category);

        return insertedCategory;
    }

}
