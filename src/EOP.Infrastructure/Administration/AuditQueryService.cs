using System.Text;
using EOP.Application.Administration.Audit;
using EOP.Application.Administration.Audit.Models;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class AuditQueryService : IAuditQueryService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public AuditQueryService(ApplicationDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public async Task<Result<PaginatedList<AuditLogListItemDto>>> GetAuditLogsAsync(
        AuditLogFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilter(filter);
        var projected = query
            .OrderByDescending(log => log.Timestamp)
            .Select(log => new AuditLogListItemDto(log.Id, log.UserId, log.Action, log.EntityType, log.EntityId, log.Timestamp));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<AuditLogDetailDto>> GetAuditLogByIdAsync(Guid auditLogId, CancellationToken cancellationToken = default)
    {
        var log = await _dbContext.AuditLogs.FirstOrDefaultAsync(entry => entry.Id == auditLogId, cancellationToken);
        if (log is null)
        {
            return Result.Failure<AuditLogDetailDto>(Error.NotFound("Admin.Audit.NotFound", "Audit log was not found."));
        }

        return Result.Success(new AuditLogDetailDto(
            log.Id, log.TenantId, log.UserId, log.Action, log.EntityType, log.EntityId,
            log.OldValues, log.NewValues, log.IpAddress, log.UserAgent, log.CorrelationId, log.Timestamp));
    }

    public async Task<Result<PaginatedList<AuditLogListItemDto>>> GetUserActivityAsync(
        Guid userId,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        return await GetAuditLogsAsync(new AuditLogFilter(UserId: userId), pagination, cancellationToken);
    }

    public async Task<Result<byte[]>> ExportAuditLogsAsync(AuditLogFilter filter, CancellationToken cancellationToken = default)
    {
        var logs = await ApplyFilter(filter)
            .OrderByDescending(log => log.Timestamp)
            .Take(10_000)
            .Select(log => new
            {
                log.Id,
                log.Timestamp,
                log.UserId,
                log.Action,
                log.EntityType,
                log.EntityId
            })
            .ToListAsync(cancellationToken);

        var builder = new StringBuilder();
        builder.AppendLine("Id,Timestamp,UserId,Action,EntityType,EntityId");
        foreach (var log in logs)
        {
            builder.AppendLine($"{log.Id},{log.Timestamp:O},{log.UserId},{log.Action},{log.EntityType},{log.EntityId}");
        }

        return Result.Success(Encoding.UTF8.GetBytes(builder.ToString()));
    }

    private IQueryable<Domain.Identity.Entities.AuditLog> ApplyFilter(AuditLogFilter filter)
    {
        var query = _dbContext.AuditLogs.AsQueryable();

        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            var tenantId = _tenantContext.TenantId.Value;
            query = query.Where(log => log.TenantId == tenantId);
        }

        if (filter.UserId.HasValue)
        {
            query = query.Where(log => log.UserId == filter.UserId.Value);
        }

        if (filter.Action.HasValue)
        {
            query = query.Where(log => log.Action == filter.Action.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.EntityType))
        {
            var entityType = filter.EntityType.Trim();
            query = query.Where(log => log.EntityType == entityType);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(log => log.Timestamp >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(log => log.Timestamp <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(log =>
                log.EntityType.ToLower().Contains(term) ||
                (log.NewValues != null && log.NewValues.ToLower().Contains(term)));
        }

        return query;
    }
}
