using EOP.BuildingBlocks.Platform;
using EOP.Domain.Platform.Repositories;
using EOP.SharedKernel.Exceptions;

namespace EOP.Infrastructure.Platform;

internal sealed class TenantResolver : ITenantResolver
{
    private readonly ITenantRepository _tenantRepository;

    public TenantResolver(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<Guid?> ResolveAsync(
        TenantResolutionContext context,
        CancellationToken cancellationToken = default)
    {
        Guid? tenantId = null;

        if (!string.IsNullOrWhiteSpace(context.TenantIdClaim) &&
            Guid.TryParse(context.TenantIdClaim, out var claimTenantId))
        {
            tenantId = claimTenantId;
        }
        else if (!string.IsNullOrWhiteSpace(context.TenantIdHeader) &&
                 Guid.TryParse(context.TenantIdHeader, out var headerTenantId))
        {
            tenantId = headerTenantId;
        }
        else if (!string.IsNullOrWhiteSpace(context.TenantSlugHeader))
        {
            var tenant = await _tenantRepository.GetBySlugAsync(
                context.TenantSlugHeader,
                cancellationToken);

            tenantId = tenant?.Id;
        }

        if (!tenantId.HasValue)
        {
            return null;
        }

        var isActive = await _tenantRepository.IsActiveAsync(tenantId.Value, cancellationToken);

        if (!isActive)
        {
            throw new DomainException("Tenant is not active or does not exist.");
        }

        return tenantId;
    }
}
