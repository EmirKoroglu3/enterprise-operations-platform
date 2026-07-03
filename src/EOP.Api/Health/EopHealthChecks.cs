using Hangfire;
using Hangfire.Storage;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EOP.Api.Health;

public sealed class HangfireHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var monitoring = JobStorage.Current.GetMonitoringApi();
            var servers = monitoring.Servers();
            return Task.FromResult(
                servers.Count > 0
                    ? HealthCheckResult.Healthy($"Hangfire servers online: {servers.Count}")
                    : HealthCheckResult.Degraded("Hangfire is running but no servers are registered."));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Hangfire is unavailable.", ex));
        }
    }
}

public sealed class SignalRHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(HealthCheckResult.Healthy("SignalR hub endpoints are registered."));
}

public sealed class StorageHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public StorageHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var provider = _configuration["Storage:Provider"] ?? "Local";
        if (!string.Equals(provider, "Local", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(HealthCheckResult.Degraded($"Storage provider '{provider}' health is not instrumented."));
        }

        var path = _configuration["Storage:LocalPath"] ?? "storage";
        try
        {
            Directory.CreateDirectory(path);
            return Task.FromResult(HealthCheckResult.Healthy("Local storage path is accessible."));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Local storage path is not accessible.", ex));
        }
    }
}

public sealed class SearchProviderHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public SearchProviderHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var provider = _configuration["Search:Provider"] ?? "PostgreSql";
        return Task.FromResult(HealthCheckResult.Healthy($"Search provider configured: {provider}"));
    }
}

public sealed class MicrosoftProviderHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public MicrosoftProviderHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var encryptionKey = _configuration["Microsoft365:TokenEncryptionKey"];
        return Task.FromResult(
            string.IsNullOrWhiteSpace(encryptionKey)
                ? HealthCheckResult.Degraded("Microsoft365 encryption key is not configured.")
                : HealthCheckResult.Healthy("Microsoft365 integration is configured."));
    }
}
