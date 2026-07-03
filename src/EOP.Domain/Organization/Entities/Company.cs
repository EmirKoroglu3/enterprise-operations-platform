using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class Company : TenantEntity
{
    private Company()
    {
    }

    public Guid? BusinessUnitId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public OrganizationEntityStatus Status { get; private set; }

    public static Company Create(
        Guid tenantId,
        string name,
        string code,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? businessUnitId = null)
    {
        ValidateName(name);
        ValidateCode(code);

        var company = new Company
        {
            Id = Guid.NewGuid(),
            BusinessUnitId = businessUnitId,
            Name = name.Trim(),
            Code = NormalizeCode(code),
            Status = OrganizationEntityStatus.Active
        };

        company.AssignTenant(tenantId);
        company.MarkAsCreated(createdById, createdAt);

        return company;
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
            throw new DomainException("Company is not active.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Company name is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Company code is required.");
        }

        if (NormalizeCode(code).Length is < 2 or > 20)
        {
            throw new DomainException("Company code must be between 2 and 20 characters.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
