using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class UserSession : TenantEntity
{
    private UserSession()
    {
    }

    public Guid UserId { get; private set; }

    public string SessionTokenHash { get; private set; } = string.Empty;

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public bool IsActive => RevokedAt is null && ExpiresAt > DateTimeOffset.UtcNow;

    public static UserSession Create(
        Guid tenantId,
        Guid userId,
        string sessionTokenHash,
        DateTimeOffset startedAt,
        DateTimeOffset expiresAt,
        string? ipAddress = null,
        string? userAgent = null)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(sessionTokenHash))
        {
            throw new DomainException("UserId and session token hash are required.");
        }

        var session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SessionTokenHash = sessionTokenHash,
            StartedAt = startedAt,
            ExpiresAt = expiresAt,
            IpAddress = ipAddress?.Trim(),
            UserAgent = userAgent?.Trim()
        };

        session.AssignTenant(tenantId);

        return session;
    }

    public void Revoke()
    {
        RevokedAt = DateTimeOffset.UtcNow;
    }
}
