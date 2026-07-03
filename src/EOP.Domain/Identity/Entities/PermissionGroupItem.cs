using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class PermissionGroupItem : BaseEntity
{
    private PermissionGroupItem()
    {
    }

    public Guid PermissionGroupId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid PermissionId { get; private set; }

    public static PermissionGroupItem Create(Guid permissionGroupId, Guid tenantId, Guid permissionId)
    {
        if (permissionGroupId == Guid.Empty || tenantId == Guid.Empty || permissionId == Guid.Empty)
        {
            throw new DomainException("Permission group item identifiers are required.");
        }

        return new PermissionGroupItem
        {
            Id = Guid.NewGuid(),
            PermissionGroupId = permissionGroupId,
            TenantId = tenantId,
            PermissionId = permissionId
        };
    }
}
