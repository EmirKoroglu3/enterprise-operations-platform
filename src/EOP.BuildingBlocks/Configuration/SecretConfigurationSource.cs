namespace EOP.BuildingBlocks.Configuration;

public enum SecretConfigurationSource
{
    Environment = 0,
    AzureKeyVault = 1,
    AwsSecretsManager = 2,
    DockerSecrets = 3,
    KubernetesSecrets = 4
}
