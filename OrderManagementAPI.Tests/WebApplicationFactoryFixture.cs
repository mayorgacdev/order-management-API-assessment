using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderManagementAPI;
using System;
using System.IO;

namespace OrderManagementAPI.Tests;

public class WebApplicationFactoryFixture : WebApplicationFactory<Program>
{
    private string? _testDbPath;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _testDbPath = Path.Combine(Path.GetTempPath(), $"test_orders_{Guid.NewGuid()}.db");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SqliteStore:ConnectionString"] = $"Data Source={_testDbPath}"
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ILogger<Program>));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning));
        });

        builder.UseEnvironment("Testing");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && _testDbPath != null && File.Exists(_testDbPath))
        {
            try
            {
                File.Delete(_testDbPath);
            }
            catch
            {
                // Ignore deletion errors in tests
            }
        }
    }
}

