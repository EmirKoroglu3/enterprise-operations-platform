using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class UserOrganizationAssignment : TenantEntity
{
    private UserOrganizationAssignment()
    {
    }

    public Guid UserId { get; private set; }

    public Guid? BusinessUnitId { get; private set; }

    public Guid? CompanyId { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public Guid? TeamId { get; private set; }

    public Guid? PositionId { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public static UserOrganizationAssignment Create(
        Guid tenantId,
        Guid userId,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? businessUnitId = null,
        Guid? companyId = null,
        Guid? branchId = null,
        Guid? departmentId = null,
        Guid? teamId = null,
        Guid? positionId = null,
        bool isPrimary = true)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.");
        }

        var assignment = new UserOrganizationAssignment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            BusinessUnitId = businessUnitId,
            CompanyId = companyId,
            BranchId = branchId,
            DepartmentId = departmentId,
            TeamId = teamId,
            PositionId = positionId,
            IsPrimary = isPrimary,
            EffectiveFrom = createdAt
        };

        assignment.AssignTenant(tenantId);
        assignment.MarkAsCreated(createdById, createdAt);

        return assignment;
    }

    public void Transfer(
        Guid? businessUnitId,
        Guid? companyId,
        Guid? branchId,
        Guid? departmentId,
        Guid? teamId,
        Guid? positionId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        if (businessUnitId == Guid.Empty || companyId == Guid.Empty || branchId == Guid.Empty ||
            departmentId == Guid.Empty || teamId == Guid.Empty || positionId == Guid.Empty)
        {
            throw new DomainException("Organization identifiers cannot be empty.");
        }

        BusinessUnitId = businessUnitId;
        CompanyId = companyId;
        BranchId = branchId;
        DepartmentId = departmentId;
        TeamId = teamId;
        PositionId = positionId;
        MarkAsUpdated(userId, timestamp);
    }

    public void End(DateTimeOffset timestamp, Guid userId)
    {
        EffectiveTo = timestamp;
        MarkAsUpdated(userId, timestamp);
    }
}
