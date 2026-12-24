using Dapper;
using Microsoft.Data.Sqlite;

namespace budget_tracker.Services;

public class DatabaseInitializer
{
    private readonly DbService _dbService;
    private readonly IWebHostEnvironment _environment;

    public DatabaseInitializer(
        DbService dbService,
        IWebHostEnvironment environment)
    {
        _dbService = dbService;
        _environment = environment;
    }

    public async Task InitializeAsync()
    {
        string schemaPath = Path.Combine(
            _environment.ContentRootPath,
            "schema.sql");

        if (!File.Exists(schemaPath))
        {
            throw new FileNotFoundException(
                "The database schema file could not be found.",
                schemaPath);
        }

        string schemaSql = await File.ReadAllTextAsync(schemaPath);

        using SqliteConnection connection = _dbService.openConnection();
        await connection.ExecuteAsync(schemaSql);
    }
}
