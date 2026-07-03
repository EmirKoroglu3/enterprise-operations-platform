using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Audit.Models;

public sealed record AuditLogListItemDto(
    Guid Id,
    Guid? UserId,
    AuditAction Action,
    string EntityType,
    Guid? EntityId,
    DateTimeOffset Timestamp);

public sealed record AuditLogDetailDto(
    Guid Id,
    Guid? TenantId,
    Guid? UserId,
    AuditAction Action,
    string EntityType,
    Guid? EntityId,
    string? OldValues,
    string? NewValues,
    string? IpAddress,
    string? UserAgent,
    Guid? CorrelationId,
    DateTimeOffset Timestamp);

public sealed record AuditLogFilter(
    Guid? UserId = null,
    AuditAction? Action = null,
    string? EntityType = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Search = null);
