using EOP.BuildingBlocks.Context;
using EOP.Infrastructure.Persistence.Configurations;

namespace EOP.Infrastructure.Common;

internal sealed class TenantContext : ITenantContext
{
    public Guid? TenantId => TenantFilterContext.CurrentTenantId;

    public bool HasTenant => TenantFilterContext.CurrentTenantId.HasValue;

    public void SetTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId cannot be empty.", nameof(tenantId));
        }

        TenantFilterContext.CurrentTenantId = tenantId;
    }

    public void Clear()
    {
        TenantFilterContext.CurrentTenantId = null;
    }
}
