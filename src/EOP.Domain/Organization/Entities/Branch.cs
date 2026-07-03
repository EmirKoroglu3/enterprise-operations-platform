using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class Branch : TenantEntity
{
    private Branch()
    {
    }

    public Guid CompanyId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string? Address { get; private set; }

    public OrganizationEntityStatus Status { get; private set; }

    public static Branch Create(
        Guid tenantId,
        Guid companyId,
        string name,
        string code,
        Guid createdById,
        DateTimeOffset createdAt,
        string? address = null)
    {
        if (companyId == Guid.Empty)
        {
            throw new DomainException("CompanyId is required.");
        }

        ValidateName(name);
        ValidateCode(code);

        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            Name = name.Trim(),
            Code = NormalizeCode(code),
            Address = address?.Trim(),
            Status = OrganizationEntityStatus.Active
        };

        branch.AssignTenant(tenantId);
        branch.MarkAsCreated(createdById, createdAt);

        return branch;
    }

    public void UpdateDetails(
        string name,
        string? address,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureActive();
        ValidateName(name);
        Name = name.Trim();
        Address = address?.Trim();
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
            throw new DomainException("Branch is not active.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Branch name is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Branch code is required.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
