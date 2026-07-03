using EOP.Api.Extensions;
using EOP.BuildingBlocks.Configuration;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting EOP API");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "EOP.Api");
    });

    builder.Services.AddApiServices(builder.Configuration);

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        EopConfigurationValidator.ValidateRequiredSecrets(builder.Configuration, requireAll: false);
    }
    else
    {
        app.ValidateEopProductionSecrets();
    }

    await app.InitializeDatabaseAsync();

    app.UseApiPipeline();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "EOP API terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
