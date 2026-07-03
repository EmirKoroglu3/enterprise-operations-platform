namespace EOP.BuildingBlocks.Configuration;

public interface ISecretConfigurationResolver
{
    SecretConfigurationSource Source { get; }

    string? GetSecret(string key);
}
