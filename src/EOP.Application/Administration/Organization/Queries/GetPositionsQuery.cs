using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetPositionsQuery(int PageNumber, int PageSize, string? Search)
    : IRequest<Result<PaginatedList<PositionListItemDto>>>;

public sealed class GetPositionsQueryValidator : AbstractValidator<GetPositionsQuery>
{
    public GetPositionsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetPositionsQueryHandler : IRequestHandler<GetPositionsQuery, Result<PaginatedList<PositionListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetPositionsQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<PositionListItemDto>>> Handle(GetPositionsQuery request, CancellationToken ct) =>
        _service.GetPositionsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
