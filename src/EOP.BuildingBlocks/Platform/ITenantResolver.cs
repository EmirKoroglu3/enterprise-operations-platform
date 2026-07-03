namespace EOP.BuildingBlocks.Platform;

public sealed record TenantResolutionContext(
    string? TenantIdHeader,
    string? TenantSlugHeader,
    string? TenantIdClaim);

public interface ITenantResolver
{
    Task<Guid?> ResolveAsync(
        TenantResolutionContext context,
        CancellationToken cancellationToken = default);
}
