using EOP.Application.Administration.Audit.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Audit.Queries;

public sealed record GetUserActivityQuery(Guid UserId, int PageNumber, int PageSize) : IRequest<Result<PaginatedList<AuditLogListItemDto>>>;

public sealed class GetUserActivityQueryValidator : AbstractValidator<GetUserActivityQuery>
{
    public GetUserActivityQueryValidator()
    {
        RuleFor(q => q.UserId).NotEmpty(); RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetUserActivityQueryHandler : IRequestHandler<GetUserActivityQuery, Result<PaginatedList<AuditLogListItemDto>>>
{
    private readonly IAuditQueryService _service;
    public GetUserActivityQueryHandler(IAuditQueryService service) => _service = service;
    public Task<Result<PaginatedList<AuditLogListItemDto>>> Handle(GetUserActivityQuery request, CancellationToken ct) =>
        _service.GetUserActivityAsync(request.UserId, new PaginationRequest(request.PageNumber, request.PageSize), ct);
}
