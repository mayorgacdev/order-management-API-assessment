using Dapper;
using Microsoft.Data.Sqlite;
using OrderManagementAPI.Services;

namespace OrderManagementAPI;

public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddScoped<INotificationService, EmailNotificationService>();
        InitializeDatabase();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }

    private static void InitializeDatabase()
    {
        var connectionString = "Data Source=orders.db";

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var createTableSql = @"
            CREATE TABLE IF NOT EXISTS Orders (
                OrderId INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerName TEXT NOT NULL,
                OrderDate TEXT NOT NULL,
                TotalAmount REAL NOT NULL,
                Status TEXT NOT NULL
            )";

        connection.Execute(createTableSql);


        // Check if we need to seed data
        var ordersSql = "SELECT COUNT(*) FROM Orders";
        var result = connection.ExecuteScalar(ordersSql);
        var count = Convert.ToInt32(result);

        if (count == 0)
        {

            var insertSql = @"
                INSERT INTO Orders (CustomerName, OrderDate, TotalAmount, Status)
                VALUES 
                    ('John Doe', datetime('now'), 150.00, 'Pending'),
                    ('Jane Smith', datetime('now'), 200.00, 'Completed'),
                    ('Bob Curtis', datetime('now'), 75.50, 'Pending'),
                    ('Magic Johnson', datetime('now'), 199.99, 'Pending'),
                    ('Michael Harris', datetime('now'), 500.00, 'Pending')";

            connection.Execute(insertSql);
        }

    }
}

