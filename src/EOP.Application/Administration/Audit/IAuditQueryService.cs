using EOP.Application.Administration.Audit.Models;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Audit;

public interface IAuditQueryService
{
    Task<Result<PaginatedList<AuditLogListItemDto>>> GetAuditLogsAsync(AuditLogFilter filter, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<AuditLogDetailDto>> GetAuditLogByIdAsync(Guid auditLogId, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<AuditLogListItemDto>>> GetUserActivityAsync(Guid userId, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<byte[]>> ExportAuditLogsAsync(AuditLogFilter filter, CancellationToken cancellationToken = default);
}
