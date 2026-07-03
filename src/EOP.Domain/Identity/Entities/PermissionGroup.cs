using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class PermissionGroup : TenantEntity
{
    private readonly List<PermissionGroupItem> _items = [];

    private PermissionGroup()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public IReadOnlyCollection<PermissionGroupItem> Items => _items.AsReadOnly();

    public static PermissionGroup Create(
        Guid tenantId,
        string name,
        string code,
        string? description,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Permission group name and code are required.");
        }

        var group = new PermissionGroup
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim().ToLowerInvariant(),
            Description = description?.Trim()
        };

        group.AssignTenant(tenantId);
        group.MarkAsCreated(createdById, createdAt);

        return group;
    }

    public void Update(string name, string? description, Guid userId, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Permission group name is required.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        MarkAsUpdated(userId, timestamp);
    }

    public void SetPermissions(IEnumerable<Guid> permissionIds, Guid userId, DateTimeOffset timestamp)
    {
        _items.Clear();

        foreach (var permissionId in permissionIds.Distinct())
        {
            _items.Add(PermissionGroupItem.Create(Id, TenantId, permissionId));
        }

        MarkAsUpdated(userId, timestamp);
    }
}
