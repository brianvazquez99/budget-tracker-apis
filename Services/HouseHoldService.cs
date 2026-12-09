using System;
using budget_tracker.models;
using budget_tracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace budget_tracker;

public class HouseHoldService
{

    private readonly DbService _dbservice;

    public HouseHoldService(DbService dbservice)
    {
        _dbservice = dbservice;
    }

    public async Task<HouseHold> getHouseHold(int householdId)
    {
        using SqliteConnection con =_dbservice.openConnection();

        string sql = "SELECT NAME from HOUSEHOLD where HOUSEHOLD_ID = @householdId";

        HouseHold household = (await con.QueryAsync<HouseHold>(sql, new {householdId})).FirstOrDefault();

        return household;
    }

    public async Task<int> InsertHousehold(string name)
    {
        using SqliteConnection con = _dbservice.openConnection();

        string sql = """
        INSERT INTO HOUSEHOLD (NAME)
        VALUES(@NAME)
        RETURNING ID
        """;

        int insertedHousehold = await con.QuerySingleAsync<int>(sql, new { NAME = name });

        return insertedHousehold;
    }


}
