using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class Role : TenantEntity
{
    private readonly List<RolePermission> _permissions = [];

    private Role()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string NormalizedName { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsSystem { get; private set; }

    public RoleScope Scope { get; private set; }

    public IReadOnlyCollection<RolePermission> Permissions => _permissions.AsReadOnly();

    public static Role Create(
        Guid id,
        Guid tenantId,
        string name,
        string? description,
        bool isSystem,
        RoleScope scope,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        ValidateName(name);

        var role = new Role
        {
            Id = id,
            Name = name.Trim(),
            NormalizedName = name.Trim().ToUpperInvariant(),
            Description = description?.Trim(),
            IsSystem = isSystem,
            Scope = scope
        };

        role.AssignTenant(tenantId);
        role.MarkAsCreated(createdById, createdAt);

        return role;
    }

    public Role Clone(
        Guid newRoleId,
        string newName,
        Guid userId,
        DateTimeOffset timestamp)
    {
        ValidateName(newName);

        var clone = Create(
            newRoleId,
            TenantId,
            newName,
            $"{Description} (clone)",
            false,
            Scope,
            userId,
            timestamp);

        foreach (var permission in _permissions)
        {
            clone.AssignPermission(permission.PermissionId, userId, timestamp);
        }

        return clone;
    }

    public void AssignPermission(Guid permissionId, Guid userId, DateTimeOffset timestamp)
    {
        if (_permissions.Any(permission => permission.PermissionId == permissionId))
        {
            return;
        }

        _permissions.Add(RolePermission.Create(Id, TenantId, permissionId));
        MarkAsUpdated(userId, timestamp);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Role name is required.");
        }
    }
}
