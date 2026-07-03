using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EOP.BuildingBlocks.Configuration;

public static class EopSecretConfigurationExtensions
{
    public static IServiceCollection AddEopSecretConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var sourceName = configuration["Secrets:PrimarySource"] ?? "Environment";
        if (!Enum.TryParse<SecretConfigurationSource>(sourceName, ignoreCase: true, out var source))
        {
            source = SecretConfigurationSource.Environment;
        }

        services.AddSingleton<ISecretConfigurationResolver>(_ => source switch
        {
            SecretConfigurationSource.AzureKeyVault => new AzureKeyVaultSecretConfigurationResolver(),
            SecretConfigurationSource.AwsSecretsManager => new AwsSecretsManagerConfigurationResolver(),
            SecretConfigurationSource.DockerSecrets => new DockerSecretsConfigurationResolver(),
            SecretConfigurationSource.KubernetesSecrets => new KubernetesSecretsConfigurationResolver(),
            _ => new EnvironmentSecretConfigurationResolver(configuration)
        });

        return services;
    }

    public static void ValidateEopProductionSecrets(this IHost host)
    {
        if (!host.Services.GetRequiredService<IHostEnvironment>().IsProduction())
        {
            return;
        }

        var configuration = host.Services.GetRequiredService<IConfiguration>();
        EopConfigurationValidator.ValidateRequiredSecrets(configuration, requireAll: true);
    }
}

public static class EopConfigurationValidator
{
    private static readonly string[] RequiredSecrets =
    [
        "ConnectionStrings:DefaultConnection",
        "Jwt:SecretKey",
        "Microsoft365:TokenEncryptionKey"
    ];

    public static void ValidateRequiredSecrets(IConfiguration configuration, bool requireAll)
    {
        var missing = RequiredSecrets
            .Where(key => string.IsNullOrWhiteSpace(configuration[key]))
            .ToList();

        if (missing.Count == 0)
        {
            return;
        }

        if (requireAll)
        {
            throw new InvalidOperationException(
                $"Missing required configuration: {string.Join(", ", missing)}. Set environment variables before starting the application.");
        }
    }
}
