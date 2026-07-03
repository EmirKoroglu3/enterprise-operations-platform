using EOP.Application.Administration.Audit.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Audit.Queries;

public sealed record GetAuditLogsQuery(int PageNumber, int PageSize, Guid? UserId, AuditAction? Action, string? EntityType, DateTimeOffset? From, DateTimeOffset? To, string? Search) : IRequest<Result<PaginatedList<AuditLogListItemDto>>>;

public sealed class GetAuditLogsQueryValidator : AbstractValidator<GetAuditLogsQuery>
{
    public GetAuditLogsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, Result<PaginatedList<AuditLogListItemDto>>>
{
    private readonly IAuditQueryService _service;
    public GetAuditLogsQueryHandler(IAuditQueryService service) => _service = service;
    public Task<Result<PaginatedList<AuditLogListItemDto>>> Handle(GetAuditLogsQuery request, CancellationToken ct) =>
        _service.GetAuditLogsAsync(new AuditLogFilter(request.UserId, request.Action, request.EntityType, request.From, request.To, request.Search), new PaginationRequest(request.PageNumber, request.PageSize), ct);
}
