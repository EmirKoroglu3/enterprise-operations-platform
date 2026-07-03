using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class Position : TenantEntity
{
    private Position()
    {
    }

    public Guid? DepartmentId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public int Level { get; private set; }

    public OrganizationEntityStatus Status { get; private set; }

    public static Position Create(
        Guid tenantId,
        string title,
        string code,
        int level,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? departmentId = null)
    {
        ValidateTitle(title);
        ValidateCode(code);

        if (departmentId == Guid.Empty)
        {
            throw new DomainException("DepartmentId cannot be empty.");
        }

        if (level < 0)
        {
            throw new DomainException("Position level cannot be negative.");
        }

        var position = new Position
        {
            Id = Guid.NewGuid(),
            DepartmentId = departmentId,
            Title = title.Trim(),
            Code = NormalizeCode(code),
            Level = level,
            Status = OrganizationEntityStatus.Active
        };

        position.AssignTenant(tenantId);
        position.MarkAsCreated(createdById, createdAt);

        return position;
    }

    public void UpdateDetails(
        string title,
        int level,
        Guid? departmentId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureActive();
        ValidateTitle(title);

        if (departmentId == Guid.Empty)
        {
            throw new DomainException("DepartmentId cannot be empty.");
        }

        if (level < 0)
        {
            throw new DomainException("Position level cannot be negative.");
        }

        Title = title.Trim();
        Level = level;
        DepartmentId = departmentId;
        MarkAsUpdated(userId, timestamp);
    }

    public void Deactivate(Guid userId, DateTimeOffset timestamp)
    {
        if (Status == OrganizationEntityStatus.Inactive)
        {
            return;
        }

        Status = OrganizationEntityStatus.Inactive;
        SoftDelete(userId, timestamp);
    }

    private void EnsureActive()
    {
        if (Status != OrganizationEntityStatus.Active)
        {
            throw new DomainException("Position is not active.");
        }
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Position title is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Position code is required.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
