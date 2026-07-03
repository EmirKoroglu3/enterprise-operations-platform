using EOP.SharedKernel.Entities;

namespace EOP.Domain.Identity.Entities;

public class RolePermission : BaseEntity
{
    private RolePermission()
    {
    }

    public Guid RoleId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid PermissionId { get; private set; }

    public static RolePermission Create(Guid roleId, Guid tenantId, Guid permissionId)
    {
        return new RolePermission
        {
            Id = Guid.NewGuid(),
            RoleId = roleId,
            TenantId = tenantId,
            PermissionId = permissionId
        };
    }
}
