using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class Team : TenantEntity
{
    private Team()
    {
    }

    public Guid DepartmentId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public OrganizationEntityStatus Status { get; private set; }

    public static Team Create(
        Guid tenantId,
        Guid departmentId,
        string name,
        string code,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (departmentId == Guid.Empty)
        {
            throw new DomainException("DepartmentId is required.");
        }

        ValidateName(name);
        ValidateCode(code);

        var team = new Team
        {
            Id = Guid.NewGuid(),
            DepartmentId = departmentId,
            Name = name.Trim(),
            Code = NormalizeCode(code),
            Status = OrganizationEntityStatus.Active
        };

        team.AssignTenant(tenantId);
        team.MarkAsCreated(createdById, createdAt);

        return team;
    }

    public void Rename(string name, Guid userId, DateTimeOffset timestamp)
    {
        EnsureActive();
        ValidateName(name);
        Name = name.Trim();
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
            throw new DomainException("Team is not active.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Team name is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Team code is required.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
