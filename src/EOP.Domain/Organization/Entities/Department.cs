using EOP.Domain.Organization.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Organization.Entities;

public class Department : TenantEntity
{
    private const int MaxDepth = 10;

    private Department()
    {
    }

    public Guid BranchId { get; private set; }

    public Guid? ParentDepartmentId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public string Path { get; private set; } = string.Empty;

    public int Depth { get; private set; }

    public DepartmentStatus Status { get; private set; }

    public static Department Create(
        Guid tenantId,
        Guid branchId,
        string name,
        string code,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? parentDepartmentId = null,
        string? parentPath = null,
        int parentDepth = 0)
    {
        if (branchId == Guid.Empty)
        {
            throw new DomainException("BranchId is required.");
        }

        if (parentDepartmentId == Guid.Empty)
        {
            throw new DomainException("ParentDepartmentId cannot be empty.");
        }

        ValidateName(name);
        ValidateCode(code);

        var depth = parentDepartmentId.HasValue ? parentDepth + 1 : 0;

        if (depth > MaxDepth)
        {
            throw new DomainException($"Department depth cannot exceed {MaxDepth} levels.");
        }

        var department = new Department
        {
            Id = Guid.NewGuid(),
            BranchId = branchId,
            ParentDepartmentId = parentDepartmentId,
            Name = name.Trim(),
            Code = NormalizeCode(code),
            Depth = depth,
            Status = DepartmentStatus.Active
        };

        department.AssignTenant(tenantId);
        department.UpdatePath(parentPath);
        department.MarkAsCreated(createdById, createdAt);

        return department;
    }

    public void Rename(string name, Guid userId, DateTimeOffset timestamp)
    {
        EnsureActive();
        ValidateName(name);
        Name = name.Trim();
        MarkAsUpdated(userId, timestamp);
    }

    public void Move(
        Guid? newParentDepartmentId,
        string? newParentPath,
        int newParentDepth,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureActive();

        if (newParentDepartmentId == Id)
        {
            throw new DomainException("Department cannot be its own parent.");
        }

        if (newParentDepartmentId == Guid.Empty)
        {
            throw new DomainException("ParentDepartmentId cannot be empty.");
        }

        var newDepth = newParentDepartmentId.HasValue ? newParentDepth + 1 : 0;

        if (newDepth > MaxDepth)
        {
            throw new DomainException($"Department depth cannot exceed {MaxDepth} levels.");
        }

        ParentDepartmentId = newParentDepartmentId;
        Depth = newDepth;
        UpdatePath(newParentPath);
        MarkAsUpdated(userId, timestamp);
    }

    public void Deactivate(Guid userId, DateTimeOffset timestamp)
    {
        if (Status != DepartmentStatus.Active)
        {
            return;
        }

        Status = DepartmentStatus.Inactive;
        SoftDelete(userId, timestamp);
    }

    public void MarkMerged(Guid userId, DateTimeOffset timestamp)
    {
        Status = DepartmentStatus.Merged;
        SoftDelete(userId, timestamp);
    }

    private void UpdatePath(string? parentPath)
    {
        Path = string.IsNullOrWhiteSpace(parentPath)
            ? $"/{Code}"
            : $"{parentPath}/{Code}";
    }

    private void EnsureActive()
    {
        if (Status != DepartmentStatus.Active)
        {
            throw new DomainException("Department is not active.");
        }
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Department name is required.");
        }
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Department code is required.");
        }
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
