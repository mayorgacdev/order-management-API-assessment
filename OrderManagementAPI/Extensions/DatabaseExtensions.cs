using Bogus;
using Microsoft.Data.Sqlite;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Options;
using System.Data;

namespace OrderManagementAPI.Extensions;

public static class DatabaseExtensions
{
    public static void InitializeDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var sqliteStore = scope.ServiceProvider.GetRequiredService<ISqliteStore>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        var sqliteStoreOptions = configuration.GetSection("SqliteStore").Get<SqliteStoreOptions>();
        if (sqliteStoreOptions == null || string.IsNullOrWhiteSpace(sqliteStoreOptions.ConnectionString))
        {
            logger.LogWarning("SqliteStore connection string is not configured");
            return;
        }

        try
        {
            var dbPath = ExtractDatabasePath(sqliteStoreOptions.ConnectionString);
            var fullDbPath = GetFullDatabasePath(dbPath);

            var dbDirectory = Path.GetDirectoryName(fullDbPath);
            if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
            {
                Directory.CreateDirectory(dbDirectory);
                logger.LogInformation("Created database directory: {Directory}", dbDirectory);
            }

            CreateDatabaseAndTables(sqliteStore, logger, fullDbPath);
            SeedDatabase(sqliteStore, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error initializing database");
            throw;
        }
    }

    private static string ExtractDatabasePath(string connectionString)
    {
        var parts = connectionString.Split(';');
        foreach (var part in parts)
        {
            var keyValue = part.Split('=', 2);
            if (keyValue.Length == 2 && keyValue[0].Trim().Equals("Data Source", StringComparison.OrdinalIgnoreCase))
            {
                return keyValue[1].Trim();
            }
        }
        return "orders.db";
    }

    private static string GetFullDatabasePath(string dbPath)
    {
        if (Path.IsPathRooted(dbPath))
        {
            return dbPath;
        }

        var projectRoot = Directory.GetCurrentDirectory();
        return Path.Combine(projectRoot, dbPath);
    }

    private static void CreateDatabaseAndTables(ISqliteStore sqliteStore, ILogger logger, string dbPath)
    {
        logger.LogInformation("Initializing database at: {DbPath}", dbPath);

        using var connection = sqliteStore.CreateConnectionFactory();

        connection.Open();

        // Create Orders table if it doesn't exist
        var createTableSql = @"
            CREATE TABLE IF NOT EXISTS Orders (
                OrderId INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerName TEXT NOT NULL,
                OrderDate TEXT NOT NULL,
                TotalAmount REAL NOT NULL,
                Status TEXT NOT NULL
            );";

        using var command = new SqliteCommand(createTableSql, connection);
        command.ExecuteNonQuery();

        logger.LogInformation("Database tables created successfully");
    }

    private static void SeedDatabase(ISqliteStore sqliteStore, ILogger logger)
    {
        using var connection = sqliteStore.CreateConnectionFactory();
        connection.Open();

        var checkDataSql = "SELECT COUNT(*) FROM Orders;";
        using var checkCommand = new SqliteCommand(checkDataSql, connection);
        var count = Convert.ToInt32(checkCommand.ExecuteScalar());

        if (count > 0)
        {
            logger.LogInformation("Database already contains {Count} orders. Skipping seed.", count);
            return;
        }

        logger.LogInformation("Seeding database with initial data...");

        var faker = new Faker();
        var statuses = new[] { "Initiated", "Processed", "Finalized" };

        var insertSql = @"
            INSERT INTO Orders (CustomerName, OrderDate, TotalAmount, Status)
            VALUES (@CustomerName, @OrderDate, @TotalAmount, @Status);";

        for (int i = 0; i < 10; i++)
        {
            var customerName = faker.Person.FullName;
            var orderDate = faker.Date.Between(DateTime.UtcNow.AddMonths(-3), DateTime.UtcNow);
            var totalAmount = faker.Finance.Amount(10, 5000, 2);
            var status = faker.PickRandom(statuses);

            using var command = new SqliteCommand(insertSql, connection);
            command.Parameters.AddWithValue("@CustomerName", customerName);
            command.Parameters.AddWithValue("@OrderDate", orderDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@TotalAmount", Math.Round(totalAmount, 2));
            command.Parameters.AddWithValue("@Status", status);

            command.ExecuteNonQuery();
        }

        logger.LogInformation("Database seeded successfully with 10 initial orders");
    }
}

