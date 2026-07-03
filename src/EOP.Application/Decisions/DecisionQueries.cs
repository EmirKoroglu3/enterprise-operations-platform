using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Decisions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Decisions;

public sealed record SearchDecisionsQuery(PaginationRequest Pagination, DecisionSearchFilter Filter) : IRequest<Result<PaginatedList<DecisionListItemDto>>>;

public sealed class SearchDecisionsQueryValidator : AbstractValidator<SearchDecisionsQuery>
{
    public SearchDecisionsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
        RuleFor(x => x.Filter.Keywords).MaximumLength(200).When(x => x.Filter.Keywords is not null);
    }
}

public sealed class SearchDecisionsQueryHandler : IRequestHandler<SearchDecisionsQuery, Result<PaginatedList<DecisionListItemDto>>>
{
    private readonly IDecisionService _service;
    public SearchDecisionsQueryHandler(IDecisionService service) => _service = service;
    public Task<Result<PaginatedList<DecisionListItemDto>>> Handle(SearchDecisionsQuery request, CancellationToken ct) =>
        _service.SearchAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetDecisionByIdQuery(Guid DecisionId) : IRequest<Result<DecisionDetailDto>>;

public sealed class GetDecisionByIdQueryValidator : AbstractValidator<GetDecisionByIdQuery>
{
    public GetDecisionByIdQueryValidator() => RuleFor(x => x.DecisionId).NotEmpty();
}

public sealed class GetDecisionByIdQueryHandler : IRequestHandler<GetDecisionByIdQuery, Result<DecisionDetailDto>>
{
    private readonly IDecisionService _service;
    public GetDecisionByIdQueryHandler(IDecisionService service) => _service = service;
    public Task<Result<DecisionDetailDto>> Handle(GetDecisionByIdQuery request, CancellationToken ct) =>
        _service.GetByIdAsync(request.DecisionId, ct);
}

public sealed record GetDecisionDashboardQuery() : IRequest<Result<DecisionDashboardDto>>;
public sealed class GetDecisionDashboardQueryHandler : IRequestHandler<GetDecisionDashboardQuery, Result<DecisionDashboardDto>>
{
    private readonly IDecisionService _service;
    public GetDecisionDashboardQueryHandler(IDecisionService service) => _service = service;
    public Task<Result<DecisionDashboardDto>> Handle(GetDecisionDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

