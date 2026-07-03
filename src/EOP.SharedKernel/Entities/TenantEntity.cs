namespace EOP.SharedKernel.Entities;

public abstract class TenantEntity : AuditableEntity, ITenantScoped
{
    public Guid TenantId { get; protected set; }

    protected void AssignTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId cannot be empty.", nameof(tenantId));
        }

        if (TenantId != Guid.Empty && TenantId != tenantId)
        {
            throw new InvalidOperationException("TenantId cannot be changed after assignment.");
        }

        TenantId = tenantId;
    }
}
