using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Documents.Models;
using EOP.BuildingBlocks.Documents;
using EOP.Domain.Documents.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Documents;

// Categories

public sealed record SearchDocumentCategoriesQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<DocumentCategoryListItemDto>>>;

public sealed class SearchDocumentCategoriesQueryValidator : AbstractValidator<SearchDocumentCategoriesQuery>
{
    public SearchDocumentCategoriesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchDocumentCategoriesQueryHandler
    : IRequestHandler<SearchDocumentCategoriesQuery, Result<PaginatedList<DocumentCategoryListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentCategoriesQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentCategoryListItemDto>>> Handle(SearchDocumentCategoriesQuery request, CancellationToken ct) =>
        _service.SearchCategoriesAsync(request.Pagination, request.Keywords, ct);
}

public sealed record GetDocumentCategoryByIdQuery(Guid CategoryId) : IRequest<Result<DocumentCategoryDetailDto>>;

public sealed class GetDocumentCategoryByIdQueryValidator : AbstractValidator<GetDocumentCategoryByIdQuery>
{
    public GetDocumentCategoryByIdQueryValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class GetDocumentCategoryByIdQueryHandler : IRequestHandler<GetDocumentCategoryByIdQuery, Result<DocumentCategoryDetailDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentCategoryByIdQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentCategoryDetailDto>> Handle(GetDocumentCategoryByIdQuery request, CancellationToken ct) =>
        _service.GetCategoryByIdAsync(request.CategoryId, ct);
}

// Types

public sealed record SearchDocumentTypesQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<DocumentTypeListItemDto>>>;

public sealed class SearchDocumentTypesQueryValidator : AbstractValidator<SearchDocumentTypesQuery>
{
    public SearchDocumentTypesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchDocumentTypesQueryHandler
    : IRequestHandler<SearchDocumentTypesQuery, Result<PaginatedList<DocumentTypeListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentTypesQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentTypeListItemDto>>> Handle(SearchDocumentTypesQuery request, CancellationToken ct) =>
        _service.SearchTypesAsync(request.Pagination, request.Keywords, ct);
}

public sealed record GetDocumentTypeByIdQuery(Guid TypeId) : IRequest<Result<DocumentTypeDetailDto>>;

public sealed class GetDocumentTypeByIdQueryValidator : AbstractValidator<GetDocumentTypeByIdQuery>
{
    public GetDocumentTypeByIdQueryValidator() => RuleFor(x => x.TypeId).NotEmpty();
}

public sealed class GetDocumentTypeByIdQueryHandler : IRequestHandler<GetDocumentTypeByIdQuery, Result<DocumentTypeDetailDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentTypeByIdQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentTypeDetailDto>> Handle(GetDocumentTypeByIdQuery request, CancellationToken ct) =>
        _service.GetTypeByIdAsync(request.TypeId, ct);
}

// Templates

public sealed record SearchDocumentTemplatesQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<DocumentTemplateListItemDto>>>;

public sealed class SearchDocumentTemplatesQueryValidator : AbstractValidator<SearchDocumentTemplatesQuery>
{
    public SearchDocumentTemplatesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchDocumentTemplatesQueryHandler
    : IRequestHandler<SearchDocumentTemplatesQuery, Result<PaginatedList<DocumentTemplateListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentTemplatesQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentTemplateListItemDto>>> Handle(SearchDocumentTemplatesQuery request, CancellationToken ct) =>
        _service.SearchTemplatesAsync(request.Pagination, request.Keywords, ct);
}

public sealed record GetDocumentTemplateByIdQuery(Guid TemplateId) : IRequest<Result<DocumentTemplateDetailDto>>;

public sealed class GetDocumentTemplateByIdQueryValidator : AbstractValidator<GetDocumentTemplateByIdQuery>
{
    public GetDocumentTemplateByIdQueryValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class GetDocumentTemplateByIdQueryHandler : IRequestHandler<GetDocumentTemplateByIdQuery, Result<DocumentTemplateDetailDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentTemplateByIdQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentTemplateDetailDto>> Handle(GetDocumentTemplateByIdQuery request, CancellationToken ct) =>
        _service.GetTemplateByIdAsync(request.TemplateId, ct);
}

// Tags

public sealed record SearchDocumentTagsQuery(PaginationRequest Pagination, string? Keywords = null)
    : IRequest<Result<PaginatedList<DocumentTagListItemDto>>>;

public sealed class SearchDocumentTagsQueryValidator : AbstractValidator<SearchDocumentTagsQuery>
{
    public SearchDocumentTagsQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchDocumentTagsQueryHandler
    : IRequestHandler<SearchDocumentTagsQuery, Result<PaginatedList<DocumentTagListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentTagsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentTagListItemDto>>> Handle(SearchDocumentTagsQuery request, CancellationToken ct) =>
        _service.SearchTagsAsync(request.Pagination, request.Keywords, ct);
}

// Documents

public sealed record SearchDocumentsQuery(PaginationRequest Pagination, DocumentSearchFilter Filter)
    : IRequest<Result<PaginatedList<DocumentListItemDto>>>;

public sealed class SearchDocumentsQueryValidator : AbstractValidator<SearchDocumentsQuery>
{
    public SearchDocumentsQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class SearchDocumentsQueryHandler
    : IRequestHandler<SearchDocumentsQuery, Result<PaginatedList<DocumentListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentListItemDto>>> Handle(SearchDocumentsQuery request, CancellationToken ct) =>
        _service.SearchDocumentsAsync(request.Pagination, request.Filter, ct);
}

public sealed record GetDocumentByIdQuery(Guid DocumentId) : IRequest<Result<DocumentDetailDto>>;

public sealed class GetDocumentByIdQueryValidator : AbstractValidator<GetDocumentByIdQuery>
{
    public GetDocumentByIdQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQuery, Result<DocumentDetailDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentByIdQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentDetailDto>> Handle(GetDocumentByIdQuery request, CancellationToken ct) =>
        _service.GetDocumentByIdAsync(request.DocumentId, ct);
}

public sealed record DownloadDocumentQuery(Guid DocumentId, int? Version = null) : IRequest<Result<DocumentDownloadDto>>;

public sealed class DownloadDocumentQueryValidator : AbstractValidator<DownloadDocumentQuery>
{
    public DownloadDocumentQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class DownloadDocumentQueryHandler : IRequestHandler<DownloadDocumentQuery, Result<DocumentDownloadDto>>
{
    private readonly IDocumentService _service;
    public DownloadDocumentQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentDownloadDto>> Handle(DownloadDocumentQuery request, CancellationToken ct) =>
        _service.DownloadDocumentAsync(request.DocumentId, request.Version, ct);
}

public sealed record GetDocumentVersionsQuery(Guid DocumentId) : IRequest<Result<IReadOnlyList<DocumentVersionDto>>>;

public sealed class GetDocumentVersionsQueryValidator : AbstractValidator<GetDocumentVersionsQuery>
{
    public GetDocumentVersionsQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class GetDocumentVersionsQueryHandler : IRequestHandler<GetDocumentVersionsQuery, Result<IReadOnlyList<DocumentVersionDto>>>
{
    private readonly IDocumentService _service;
    public GetDocumentVersionsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<IReadOnlyList<DocumentVersionDto>>> Handle(GetDocumentVersionsQuery request, CancellationToken ct) =>
        _service.GetVersionsAsync(request.DocumentId, ct);
}

public sealed record CompareDocumentVersionsQuery(Guid DocumentId, CompareDocumentVersionsRequest Request)
    : IRequest<Result<DocumentVersionCompareDto>>;

public sealed class CompareDocumentVersionsQueryValidator : AbstractValidator<CompareDocumentVersionsQuery>
{
    public CompareDocumentVersionsQueryValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.LeftVersionNumber).GreaterThan(0);
        RuleFor(x => x.Request.RightVersionNumber).GreaterThan(0);
        RuleFor(x => x.Request).Must(r => r.LeftVersionNumber != r.RightVersionNumber)
            .WithMessage("Left and right version numbers must differ.");
    }
}

public sealed class CompareDocumentVersionsQueryHandler : IRequestHandler<CompareDocumentVersionsQuery, Result<DocumentVersionCompareDto>>
{
    private readonly IDocumentService _service;
    public CompareDocumentVersionsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentVersionCompareDto>> Handle(CompareDocumentVersionsQuery request, CancellationToken ct) =>
        _service.CompareVersionsAsync(request.DocumentId, request.Request, ct);
}

// Folders

public sealed record SearchDocumentFoldersQuery(
    PaginationRequest Pagination, Guid? ParentFolderId = null, string? Keywords = null)
    : IRequest<Result<PaginatedList<DocumentFolderListItemDto>>>;

public sealed class SearchDocumentFoldersQueryValidator : AbstractValidator<SearchDocumentFoldersQuery>
{
    public SearchDocumentFoldersQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class SearchDocumentFoldersQueryHandler
    : IRequestHandler<SearchDocumentFoldersQuery, Result<PaginatedList<DocumentFolderListItemDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentFoldersQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentFolderListItemDto>>> Handle(SearchDocumentFoldersQuery request, CancellationToken ct) =>
        _service.SearchFoldersAsync(request.Pagination, request.ParentFolderId, request.Keywords, ct);
}

public sealed record GetDocumentFolderByIdQuery(Guid FolderId) : IRequest<Result<DocumentFolderDetailDto>>;

public sealed class GetDocumentFolderByIdQueryValidator : AbstractValidator<GetDocumentFolderByIdQuery>
{
    public GetDocumentFolderByIdQueryValidator() => RuleFor(x => x.FolderId).NotEmpty();
}

public sealed class GetDocumentFolderByIdQueryHandler : IRequestHandler<GetDocumentFolderByIdQuery, Result<DocumentFolderDetailDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentFolderByIdQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentFolderDetailDto>> Handle(GetDocumentFolderByIdQuery request, CancellationToken ct) =>
        _service.GetFolderByIdAsync(request.FolderId, ct);
}

// Checkout

public sealed record GetDocumentCheckoutStateQuery(Guid DocumentId) : IRequest<Result<DocumentCheckoutDto>>;

public sealed class GetDocumentCheckoutStateQueryValidator : AbstractValidator<GetDocumentCheckoutStateQuery>
{
    public GetDocumentCheckoutStateQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class GetDocumentCheckoutStateQueryHandler : IRequestHandler<GetDocumentCheckoutStateQuery, Result<DocumentCheckoutDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentCheckoutStateQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentCheckoutDto>> Handle(GetDocumentCheckoutStateQuery request, CancellationToken ct) =>
        _service.GetCheckoutStateAsync(request.DocumentId, ct);
}

// Favorites & recent

public sealed record GetDocumentFavoritesQuery(PaginationRequest Pagination)
    : IRequest<Result<PaginatedList<DocumentFavoriteDto>>>;

public sealed class GetDocumentFavoritesQueryValidator : AbstractValidator<GetDocumentFavoritesQuery>
{
    public GetDocumentFavoritesQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class GetDocumentFavoritesQueryHandler
    : IRequestHandler<GetDocumentFavoritesQuery, Result<PaginatedList<DocumentFavoriteDto>>>
{
    private readonly IDocumentService _service;
    public GetDocumentFavoritesQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentFavoriteDto>>> Handle(GetDocumentFavoritesQuery request, CancellationToken ct) =>
        _service.GetFavoritesAsync(request.Pagination, ct);
}

public sealed record GetRecentDocumentsQuery(PaginationRequest Pagination)
    : IRequest<Result<PaginatedList<DocumentRecentAccessDto>>>;

public sealed class GetRecentDocumentsQueryValidator : AbstractValidator<GetRecentDocumentsQuery>
{
    public GetRecentDocumentsQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class GetRecentDocumentsQueryHandler
    : IRequestHandler<GetRecentDocumentsQuery, Result<PaginatedList<DocumentRecentAccessDto>>>
{
    private readonly IDocumentService _service;
    public GetRecentDocumentsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentRecentAccessDto>>> Handle(GetRecentDocumentsQuery request, CancellationToken ct) =>
        _service.GetRecentDocumentsAsync(request.Pagination, ct);
}

// Sharing

public sealed record GetDocumentShareLinksQuery(Guid DocumentId, PaginationRequest Pagination)
    : IRequest<Result<PaginatedList<DocumentShareLinkDto>>>;

public sealed class GetDocumentShareLinksQueryValidator : AbstractValidator<GetDocumentShareLinksQuery>
{
    public GetDocumentShareLinksQueryValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Pagination).NotNull();
    }
}

public sealed class GetDocumentShareLinksQueryHandler
    : IRequestHandler<GetDocumentShareLinksQuery, Result<PaginatedList<DocumentShareLinkDto>>>
{
    private readonly IDocumentService _service;
    public GetDocumentShareLinksQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentShareLinkDto>>> Handle(GetDocumentShareLinksQuery request, CancellationToken ct) =>
        _service.GetShareLinksAsync(request.DocumentId, request.Pagination, ct);
}

public sealed record GetSharedWithMeDocumentsQuery(PaginationRequest Pagination)
    : IRequest<Result<PaginatedList<SharedDocumentListItemDto>>>;

public sealed class GetSharedWithMeDocumentsQueryValidator : AbstractValidator<GetSharedWithMeDocumentsQuery>
{
    public GetSharedWithMeDocumentsQueryValidator() => RuleFor(x => x.Pagination).NotNull();
}

public sealed class GetSharedWithMeDocumentsQueryHandler
    : IRequestHandler<GetSharedWithMeDocumentsQuery, Result<PaginatedList<SharedDocumentListItemDto>>>
{
    private readonly IDocumentService _service;
    public GetSharedWithMeDocumentsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<SharedDocumentListItemDto>>> Handle(GetSharedWithMeDocumentsQuery request, CancellationToken ct) =>
        _service.GetSharedWithMeAsync(request.Pagination, ct);
}

public sealed record DownloadSharedDocumentQuery(string Token) : IRequest<Result<DocumentDownloadDto>>;

public sealed class DownloadSharedDocumentQueryValidator : AbstractValidator<DownloadSharedDocumentQuery>
{
    public DownloadSharedDocumentQueryValidator() => RuleFor(x => x.Token).NotEmpty();
}

public sealed class DownloadSharedDocumentQueryHandler : IRequestHandler<DownloadSharedDocumentQuery, Result<DocumentDownloadDto>>
{
    private readonly IDocumentService _service;
    public DownloadSharedDocumentQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentDownloadDto>> Handle(DownloadSharedDocumentQuery request, CancellationToken ct) =>
        _service.DownloadViaShareTokenAsync(request.Token, ct);
}

// Permissions

public sealed record GetDocumentPermissionsQuery(Guid DocumentId) : IRequest<Result<DocumentPermissionsDto>>;

public sealed class GetDocumentPermissionsQueryValidator : AbstractValidator<GetDocumentPermissionsQuery>
{
    public GetDocumentPermissionsQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class GetDocumentPermissionsQueryHandler : IRequestHandler<GetDocumentPermissionsQuery, Result<DocumentPermissionsDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentPermissionsQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentPermissionsDto>> Handle(GetDocumentPermissionsQuery request, CancellationToken ct) =>
        _service.GetDocumentPermissionsAsync(request.DocumentId, ct);
}

// Dashboard & audit

public sealed record GetDocumentDashboardQuery : IRequest<Result<DocumentDashboardDto>>;

public sealed class GetDocumentDashboardQueryHandler : IRequestHandler<GetDocumentDashboardQuery, Result<DocumentDashboardDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentDashboardQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentDashboardDto>> Handle(GetDocumentDashboardQuery request, CancellationToken ct) =>
        _service.GetDashboardAsync(ct);
}

public sealed record SearchDocumentAuditQuery(PaginationRequest Pagination, DocumentAuditSearchFilter Filter)
    : IRequest<Result<PaginatedList<DocumentAuditEntryDto>>>;

public sealed class SearchDocumentAuditQueryValidator : AbstractValidator<SearchDocumentAuditQuery>
{
    public SearchDocumentAuditQueryValidator()
    {
        RuleFor(x => x.Pagination.PageNumber).GreaterThan(0);
        RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 200);
    }
}

public sealed class SearchDocumentAuditQueryHandler
    : IRequestHandler<SearchDocumentAuditQuery, Result<PaginatedList<DocumentAuditEntryDto>>>
{
    private readonly IDocumentService _service;
    public SearchDocumentAuditQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<PaginatedList<DocumentAuditEntryDto>>> Handle(SearchDocumentAuditQuery request, CancellationToken ct) =>
        _service.SearchAuditEntriesAsync(request.Pagination, request.Filter, ct);
}

// Preview

public sealed record GetDocumentPreviewInfoQuery(Guid DocumentId, int? VersionNumber = null)
    : IRequest<Result<DocumentPreviewInfoDto>>;

public sealed class GetDocumentPreviewInfoQueryValidator : AbstractValidator<GetDocumentPreviewInfoQuery>
{
    public GetDocumentPreviewInfoQueryValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class GetDocumentPreviewInfoQueryHandler : IRequestHandler<GetDocumentPreviewInfoQuery, Result<DocumentPreviewInfoDto>>
{
    private readonly IDocumentService _service;
    public GetDocumentPreviewInfoQueryHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentPreviewInfoDto>> Handle(GetDocumentPreviewInfoQuery request, CancellationToken ct) =>
        _service.GetPreviewInfoAsync(new DocumentPreviewRequest(request.DocumentId, request.VersionNumber), ct);
}
