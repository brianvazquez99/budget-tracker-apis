using Microsoft.Data.Sqlite;

namespace budget_tracker.Services;
public class DbService
{

    private readonly IConfiguration _config;

    public DbService(IConfiguration config)
    {
        _config = config;

    }

    public SqliteConnection openConnection()
    {
        string conString = _config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "The DefaultConnection connection string is not configured.");

        var connection = new SqliteConnection(conString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

}
