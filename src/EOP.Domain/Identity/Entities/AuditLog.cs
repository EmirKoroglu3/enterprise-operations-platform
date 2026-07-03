using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Entities;

namespace EOP.Domain.Identity.Entities;

public class AuditLog : BaseEntity
{
    private AuditLog()
    {
    }

    public Guid? TenantId { get; private set; }

    public Guid? UserId { get; private set; }

    public AuditAction Action { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public Guid? EntityId { get; private set; }

    public string? OldValues { get; private set; }

    public string? NewValues { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public Guid? CorrelationId { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public static AuditLog Create(
        AuditAction action,
        string entityType,
        Guid? entityId,
        Guid? tenantId,
        Guid? userId,
        string? oldValues,
        string? newValues,
        string? ipAddress,
        string? userAgent,
        Guid? correlationId,
        DateTimeOffset timestamp)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            TenantId = tenantId,
            UserId = userId,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            CorrelationId = correlationId,
            Timestamp = timestamp
        };
    }
}
