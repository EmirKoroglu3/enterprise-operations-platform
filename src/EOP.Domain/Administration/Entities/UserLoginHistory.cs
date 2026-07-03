using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class UserLoginHistory : TenantEntity
{
    private UserLoginHistory()
    {
    }

    public Guid UserId { get; private set; }

    public bool Succeeded { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public static UserLoginHistory Create(
        Guid tenantId,
        Guid userId,
        bool succeeded,
        DateTimeOffset occurredAt,
        string? ipAddress = null,
        string? userAgent = null,
        string? failureReason = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("UserId is required.");
        }

        var entry = new UserLoginHistory
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Succeeded = succeeded,
            OccurredAt = occurredAt,
            IpAddress = ipAddress?.Trim(),
            UserAgent = userAgent?.Trim(),
            FailureReason = failureReason?.Trim()
        };

        entry.AssignTenant(tenantId);

        return entry;
    }
}
