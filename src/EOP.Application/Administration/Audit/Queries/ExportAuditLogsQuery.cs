using EOP.Application.Administration.Audit.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Audit.Queries;

public sealed record ExportAuditLogsQuery(Guid? UserId, AuditAction? Action, string? EntityType, DateTimeOffset? From, DateTimeOffset? To, string? Search) : IRequest<Result<byte[]>>;

public sealed class ExportAuditLogsQueryValidator : AbstractValidator<ExportAuditLogsQuery>
{
    public ExportAuditLogsQueryValidator()
    {
        
    }
}

public sealed class ExportAuditLogsQueryHandler : IRequestHandler<ExportAuditLogsQuery, Result<byte[]>>
{
    private readonly IAuditQueryService _service;
    public ExportAuditLogsQueryHandler(IAuditQueryService service) => _service = service;
    public Task<Result<byte[]>> Handle(ExportAuditLogsQuery request, CancellationToken ct) =>
        _service.ExportAuditLogsAsync(new AuditLogFilter(request.UserId, request.Action, request.EntityType, request.From, request.To, request.Search), ct);
}
