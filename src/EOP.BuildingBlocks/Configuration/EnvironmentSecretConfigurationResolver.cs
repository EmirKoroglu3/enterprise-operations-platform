using Microsoft.Extensions.Configuration;

namespace EOP.BuildingBlocks.Configuration;

public sealed class EnvironmentSecretConfigurationResolver : ISecretConfigurationResolver
{
    private readonly IConfiguration _configuration;

    public EnvironmentSecretConfigurationResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SecretConfigurationSource Source => SecretConfigurationSource.Environment;

    public string? GetSecret(string key) => _configuration[key];
}
