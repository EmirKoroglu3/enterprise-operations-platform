using EOP.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EOP.Api.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        var configuration = app.Configuration;
        var autoMigrate = app.Environment.IsDevelopment()
            && configuration.GetValue("Database:AutoMigrate", true);
        var autoSeed = app.Environment.IsDevelopment()
            && configuration.GetValue("Database:AutoSeed", true);

        if (!autoMigrate && !autoSeed)
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseInitializer>>();

        try
        {
            var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
            await initializer.InitializeAsync(autoMigrate, autoSeed);
            logger.LogInformation("Database initialization completed.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database initialization failed.");
            throw;
        }
    }
}
