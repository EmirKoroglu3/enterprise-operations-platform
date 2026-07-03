namespace EOP.Application.Administration.Overview.Models;

public sealed record AdminOverviewDto(
    int UserCount,
    int TenantCount,
    int RoleCount,
    int AuditLogCount,
    int FailedLoginCount,
    long StorageBytes,
    int ActiveSessions,
    int RecentAuditCount);
