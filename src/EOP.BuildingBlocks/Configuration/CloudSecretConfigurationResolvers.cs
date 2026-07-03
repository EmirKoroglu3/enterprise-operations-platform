namespace EOP.BuildingBlocks.Configuration;

public sealed class AzureKeyVaultSecretConfigurationResolver : ISecretConfigurationResolver
{
    public SecretConfigurationSource Source => SecretConfigurationSource.AzureKeyVault;

    public string? GetSecret(string key) =>
        throw new NotSupportedException(
            "Azure Key Vault secret resolution is not implemented. Configure Azure.Extensions.AspNetCore.Configuration.Secrets in production.");
}

public sealed class AwsSecretsManagerConfigurationResolver : ISecretConfigurationResolver
{
    public SecretConfigurationSource Source => SecretConfigurationSource.AwsSecretsManager;

    public string? GetSecret(string key) =>
        throw new NotSupportedException(
            "AWS Secrets Manager resolution is not implemented. Register a custom provider in production.");
}

public sealed class DockerSecretsConfigurationResolver : ISecretConfigurationResolver
{
    public SecretConfigurationSource Source => SecretConfigurationSource.DockerSecrets;

    public string? GetSecret(string key) =>
        throw new NotSupportedException(
            "Docker secrets resolution is not implemented. Mount secrets under /run/secrets and register a provider.");
}

public sealed class KubernetesSecretsConfigurationResolver : ISecretConfigurationResolver
{
    public SecretConfigurationSource Source => SecretConfigurationSource.KubernetesSecrets;

    public string? GetSecret(string key) =>
        throw new NotSupportedException(
            "Kubernetes secrets resolution is not implemented. Use mounted secret volumes in production.");
}
