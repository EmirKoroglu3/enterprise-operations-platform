using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class BusinessUnit : TenantEntity
{
    private BusinessUnit()
    {
    }

    public Guid? ParentBusinessUnitId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public OrganizationEntityStatus Status { get; private set; }

    public static BusinessUnit Create(
        Guid tenantId,
        string name,
        string code,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? parentBusinessUnitId = null)
    {
        if (parentBusinessUnitId == Guid.Empty)
        {
            throw new DomainException("ParentBusinessUnitId cannot be empty.");
        }

        ValidateName(name);
        ValidateCode(code);

        var businessUnit = new BusinessUnit
        {
            Id = Guid.NewGuid(),
            ParentBusinessUnitId = parentBusinessUnitId,
            Name = name.Trim(),
            Code = NormalizeCode(code),
            Status = OrganizationEntityStatus.Active
        };

        businessUnit.AssignTenant(tenantId);
        businessUnit.MarkAsCreated(createdById, createdAt);

        return businessUnit;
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
            throw new DomainException("Business unit is not active.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Business unit name is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Business unit code is required.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
