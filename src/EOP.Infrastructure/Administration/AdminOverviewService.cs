using EOP.Application.Administration.Overview;
using EOP.Application.Administration.Overview.Models;
using EOP.BuildingBlocks.Context;
using EOP.Domain.Identity.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class AdminOverviewService : IAdminOverviewService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public AdminOverviewService(ApplicationDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<Result<AdminOverviewDto>> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            return Result.Failure<AdminOverviewDto>(
                Error.Validation("Admin.TenantRequired", "Tenant context is required."));
        }

        var tenantId = _tenantContext.TenantId.Value;

        var userCount = await _dbContext.UserTenantMemberships
            .CountAsync(m => m.TenantId == tenantId, cancellationToken);

        var tenantCount = await _dbContext.Tenants.CountAsync(cancellationToken);
        var roleCount = await _dbContext.AuthorizationRoles.CountAsync(cancellationToken);
        var auditLogCount = await _dbContext.AuditLogs.CountAsync(a => a.TenantId == tenantId, cancellationToken);
        var failedLoginCount = await _dbContext.UserLoginHistories
            .CountAsync(h => h.TenantId == tenantId && !h.Succeeded, cancellationToken);
        var storageBytes = await _dbContext.StoredFiles
            .Where(f => f.TenantId == tenantId)
            .SumAsync(f => (long?)f.SizeInBytes, cancellationToken) ?? 0L;
        var activeSessions = await _dbContext.UserSessions
            .CountAsync(
                s => s.TenantId == tenantId && s.RevokedAt == null && s.ExpiresAt > DateTimeOffset.UtcNow,
                cancellationToken);
        var recentAuditCount = await _dbContext.AuditLogs
            .CountAsync(
                a => a.TenantId == tenantId && a.Timestamp >= DateTimeOffset.UtcNow.AddDays(-7),
                cancellationToken);

        return Result.Success(new AdminOverviewDto(
            userCount,
            tenantCount,
            roleCount,
            auditLogCount,
            failedLoginCount,
            storageBytes,
            activeSessions,
            recentAuditCount));
    }
}
