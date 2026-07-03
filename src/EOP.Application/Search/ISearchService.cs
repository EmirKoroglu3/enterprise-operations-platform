using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Search.Models;
using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Search;

public interface ISearchService
{
    Task<Result<GlobalSearchResultDto>> SearchAsync(GlobalSearchRequest request, CancellationToken ct = default);
    Task<Result<GlobalSearchResultDto>> AdvancedSearchAsync(AdvancedSearchRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SearchSuggestionDto>>> GetSuggestionsAsync(string prefix, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SearchHistoryItemDto>>> GetHistoryAsync(PaginationRequest pagination, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SavedSearchDto>>> GetSavedSearchesAsync(CancellationToken ct = default);
    Task<Result<Guid>> SaveSearchAsync(SaveSearchRequest request, CancellationToken ct = default);
    Task<Result> DeleteSavedSearchAsync(Guid savedSearchId, CancellationToken ct = default);
    Task<Result> PinSavedSearchAsync(Guid savedSearchId, bool isPinned, CancellationToken ct = default);
    Task<Result<SearchDashboardDto>> GetDashboardAsync(CancellationToken ct = default);
    Task<Result> TriggerIndexJobAsync(SearchIndexJobType jobType, CancellationToken ct = default);
    Task<Result> ProcessIndexJobAsync(SearchIndexJobType jobType, Guid tenantId, CancellationToken ct = default);
}
