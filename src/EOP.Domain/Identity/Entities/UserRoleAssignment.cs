using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class UserRoleAssignment : BaseEntity
{
    private UserRoleAssignment()
    {
    }

    public Guid UserId { get; private set; }

    public Guid RoleId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public static UserRoleAssignment Create(
        Guid userId,
        Guid roleId,
        Guid tenantId,
        Guid? departmentId = null)
    {
        if (userId == Guid.Empty || roleId == Guid.Empty || tenantId == Guid.Empty)
        {
            throw new DomainException("UserId, RoleId and TenantId are required.");
        }

        if (departmentId == Guid.Empty)
        {
            throw new DomainException("DepartmentId cannot be empty.");
        }

        return new UserRoleAssignment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            TenantId = tenantId,
            DepartmentId = departmentId
        };
    }
}
