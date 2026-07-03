using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Search.Models;
using EOP.Domain.Search.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Search;

public sealed record GlobalSearchQuery(GlobalSearchRequest Request) : IRequest<Result<GlobalSearchResultDto>>;

public sealed class GlobalSearchQueryValidator : AbstractValidator<GlobalSearchQuery>
{
    public GlobalSearchQueryValidator() => RuleFor(x => x.Request.Query).NotEmpty().MinimumLength(2);
}

public sealed class GlobalSearchQueryHandler : IRequestHandler<GlobalSearchQuery, Result<GlobalSearchResultDto>>
{
    private readonly ISearchService _service;
    public GlobalSearchQueryHandler(ISearchService service) => _service = service;
    public Task<Result<GlobalSearchResultDto>> Handle(GlobalSearchQuery request, CancellationToken ct) =>
        _service.SearchAsync(request.Request, ct);
}

public sealed record AdvancedSearchQuery(AdvancedSearchRequest Request) : IRequest<Result<GlobalSearchResultDto>>;

public sealed class AdvancedSearchQueryHandler : IRequestHandler<AdvancedSearchQuery, Result<GlobalSearchResultDto>>
{
    private readonly ISearchService _service;
    public AdvancedSearchQueryHandler(ISearchService service) => _service = service;
    public Task<Result<GlobalSearchResultDto>> Handle(AdvancedSearchQuery request, CancellationToken ct) =>
        _service.AdvancedSearchAsync(request.Request, ct);
}

public sealed record GetSearchSuggestionsQuery(string Prefix) : IRequest<Result<IReadOnlyList<SearchSuggestionDto>>>;

public sealed class GetSearchSuggestionsQueryValidator : AbstractValidator<GetSearchSuggestionsQuery>
{
    public GetSearchSuggestionsQueryValidator() => RuleFor(x => x.Prefix).MinimumLength(1);
}

public sealed class GetSearchSuggestionsQueryHandler : IRequestHandler<GetSearchSuggestionsQuery, Result<IReadOnlyList<SearchSuggestionDto>>>
{
    private readonly ISearchService _service;
    public GetSearchSuggestionsQueryHandler(ISearchService service) => _service = service;
    public Task<Result<IReadOnlyList<SearchSuggestionDto>>> Handle(GetSearchSuggestionsQuery request, CancellationToken ct) =>
        _service.GetSuggestionsAsync(request.Prefix, ct);
}

public sealed record GetSearchHistoryQuery(PaginationRequest Pagination) : IRequest<Result<IReadOnlyList<SearchHistoryItemDto>>>;

public sealed class GetSearchHistoryQueryHandler : IRequestHandler<GetSearchHistoryQuery, Result<IReadOnlyList<SearchHistoryItemDto>>>
{
    private readonly ISearchService _service;
    public GetSearchHistoryQueryHandler(ISearchService service) => _service = service;
    public Task<Result<IReadOnlyList<SearchHistoryItemDto>>> Handle(GetSearchHistoryQuery request, CancellationToken ct) =>
        _service.GetHistoryAsync(request.Pagination, ct);
}

public sealed record GetSavedSearchesQuery() : IRequest<Result<IReadOnlyList<SavedSearchDto>>>;

public sealed class GetSavedSearchesQueryHandler : IRequestHandler<GetSavedSearchesQuery, Result<IReadOnlyList<SavedSearchDto>>>
{
    private readonly ISearchService _service;
    public GetSavedSearchesQueryHandler(ISearchService service) => _service = service;
    public Task<Result<IReadOnlyList<SavedSearchDto>>> Handle(GetSavedSearchesQuery request, CancellationToken ct) =>
        _service.GetSavedSearchesAsync(ct);
}

public sealed record GetSearchDashboardQuery() : IRequest<Result<SearchDashboardDto>>;

public sealed class GetSearchDashboardQueryHandler : IRequestHandler<GetSearchDashboardQuery, Result<SearchDashboardDto>>
{
    private readonly ISearchService _service;
    public GetSearchDashboardQueryHandler(ISearchService service) => _service = service;
    public Task<Result<SearchDashboardDto>> Handle(GetSearchDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}
