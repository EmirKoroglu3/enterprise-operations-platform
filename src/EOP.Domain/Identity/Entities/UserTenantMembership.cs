using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class UserTenantMembership : BaseEntity
{
    private UserTenantMembership()
    {
    }

    public Guid UserId { get; private set; }

    public Guid TenantId { get; private set; }

    public bool IsDefault { get; private set; }

    public DateTimeOffset JoinedAt { get; private set; }

    public static UserTenantMembership Create(
        Guid userId,
        Guid tenantId,
        bool isDefault,
        DateTimeOffset joinedAt)
    {
        if (userId == Guid.Empty || tenantId == Guid.Empty)
        {
            throw new DomainException("UserId and TenantId are required.");
        }

        return new UserTenantMembership
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TenantId = tenantId,
            IsDefault = isDefault,
            JoinedAt = joinedAt
        };
    }
}
