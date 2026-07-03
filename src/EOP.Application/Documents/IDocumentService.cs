using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Documents.Models;
using EOP.BuildingBlocks.Documents;
using EOP.SharedKernel.Results;

namespace EOP.Application.Documents;

public interface IDocumentService
{
    // Catalog — categories
    Task<Result<PaginatedList<DocumentCategoryListItemDto>>> SearchCategoriesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default);

    Task<Result<DocumentCategoryDetailDto>> GetCategoryByIdAsync(Guid categoryId, CancellationToken ct = default);

    Task<Result<Guid>> CreateCategoryAsync(CreateDocumentCategoryRequest request, CancellationToken ct = default);

    Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateDocumentCategoryRequest request, CancellationToken ct = default);

    Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default);

    // Catalog — types
    Task<Result<PaginatedList<DocumentTypeListItemDto>>> SearchTypesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default);

    Task<Result<DocumentTypeDetailDto>> GetTypeByIdAsync(Guid typeId, CancellationToken ct = default);

    Task<Result<Guid>> CreateTypeAsync(CreateDocumentTypeRequest request, CancellationToken ct = default);

    Task<Result> UpdateTypeAsync(Guid typeId, UpdateDocumentTypeRequest request, CancellationToken ct = default);

    Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default);

    // Catalog — templates
    Task<Result<PaginatedList<DocumentTemplateListItemDto>>> SearchTemplatesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default);

    Task<Result<DocumentTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken ct = default);

    Task<Result<Guid>> CreateTemplateAsync(CreateDocumentTemplateRequest request, CancellationToken ct = default);

    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateDocumentTemplateRequest request, CancellationToken ct = default);

    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default);

    // Catalog — tags
    Task<Result<PaginatedList<DocumentTagListItemDto>>> SearchTagsAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default);

    Task<Result<Guid>> CreateTagAsync(CreateDocumentTagRequest request, CancellationToken ct = default);

    Task<Result> DeleteTagAsync(Guid tagId, CancellationToken ct = default);

    // Documents
    Task<Result<PaginatedList<DocumentListItemDto>>> SearchDocumentsAsync(
        PaginationRequest pagination, DocumentSearchFilter filter, CancellationToken ct = default);

    Task<Result<DocumentDetailDto>> GetDocumentByIdAsync(Guid documentId, CancellationToken ct = default);

    Task<Result<Guid>> UploadDocumentAsync(UploadDocumentRequest request, CancellationToken ct = default);

    Task<Result> UpdateDocumentMetadataAsync(
        Guid documentId, UpdateDocumentMetadataRequest request, CancellationToken ct = default);

    Task<Result> DeleteDocumentAsync(Guid documentId, CancellationToken ct = default);

    Task<Result<DocumentDownloadDto>> DownloadDocumentAsync(
        Guid documentId, int? version = null, CancellationToken ct = default);

    // Versions
    Task<Result<IReadOnlyList<DocumentVersionDto>>> GetVersionsAsync(Guid documentId, CancellationToken ct = default);

    Task<Result<int>> UploadVersionAsync(
        Guid documentId, UploadDocumentVersionRequest request, CancellationToken ct = default);

    Task<Result<int>> RestoreVersionAsync(
        Guid documentId, RestoreDocumentVersionRequest request, CancellationToken ct = default);

    Task<Result<DocumentVersionCompareDto>> CompareVersionsAsync(
        Guid documentId, CompareDocumentVersionsRequest request, CancellationToken ct = default);

    // Folders
    Task<Result<PaginatedList<DocumentFolderListItemDto>>> SearchFoldersAsync(
        PaginationRequest pagination, Guid? parentFolderId = null, string? keywords = null, CancellationToken ct = default);

    Task<Result<DocumentFolderDetailDto>> GetFolderByIdAsync(Guid folderId, CancellationToken ct = default);

    Task<Result<Guid>> CreateFolderAsync(CreateDocumentFolderRequest request, CancellationToken ct = default);

    Task<Result> UpdateFolderAsync(Guid folderId, UpdateDocumentFolderRequest request, CancellationToken ct = default);

    Task<Result> DeleteFolderAsync(Guid folderId, CancellationToken ct = default);

    // Checkout
    Task<Result<DocumentCheckoutDto>> GetCheckoutStateAsync(Guid documentId, CancellationToken ct = default);

    Task<Result> CheckOutDocumentAsync(Guid documentId, CancellationToken ct = default);

    Task<Result> CheckInDocumentAsync(Guid documentId, CancellationToken ct = default);

    Task<Result> LockDocumentAsync(Guid documentId, LockDocumentRequest request, CancellationToken ct = default);

    Task<Result> UnlockDocumentAsync(Guid documentId, CancellationToken ct = default);

    // Favorites
    Task<Result<PaginatedList<DocumentFavoriteDto>>> GetFavoritesAsync(
        PaginationRequest pagination, CancellationToken ct = default);

    Task<Result> AddFavoriteAsync(Guid documentId, CancellationToken ct = default);

    Task<Result> RemoveFavoriteAsync(Guid documentId, CancellationToken ct = default);

    // Recent
    Task<Result<PaginatedList<DocumentRecentAccessDto>>> GetRecentDocumentsAsync(
        PaginationRequest pagination, CancellationToken ct = default);

    // Sharing
    Task<Result<Guid>> ShareInternalAsync(
        Guid documentId, ShareDocumentInternalRequest request, CancellationToken ct = default);

    Task<Result<DocumentShareLinkDto>> CreateTemporaryShareLinkAsync(
        Guid documentId, CreateTemporaryShareLinkRequest request, CancellationToken ct = default);

    Task<Result> RevokeShareLinkAsync(Guid shareLinkId, CancellationToken ct = default);

    Task<Result<PaginatedList<DocumentShareLinkDto>>> GetShareLinksAsync(
        Guid documentId, PaginationRequest pagination, CancellationToken ct = default);

    Task<Result<PaginatedList<SharedDocumentListItemDto>>> GetSharedWithMeAsync(
        PaginationRequest pagination, CancellationToken ct = default);

    Task<Result<DocumentDownloadDto>> DownloadViaShareTokenAsync(string token, CancellationToken ct = default);

    // Permissions
    Task<Result<DocumentPermissionsDto>> GetDocumentPermissionsAsync(Guid documentId, CancellationToken ct = default);

    Task<Result<Guid>> GrantUserPermissionAsync(
        Guid documentId, GrantDocumentUserPermissionRequest request, CancellationToken ct = default);

    Task<Result<Guid>> GrantRolePermissionAsync(
        Guid documentId, GrantDocumentRolePermissionRequest request, CancellationToken ct = default);

    Task<Result> RevokePermissionAsync(Guid grantId, CancellationToken ct = default);

    Task<Result<Guid>> GrantDepartmentPermissionAsync(
        Guid documentId, GrantDocumentDepartmentPermissionRequest request, CancellationToken ct = default);

    Task<Result> RevokeDepartmentGrantAsync(Guid grantId, CancellationToken ct = default);

    // Dashboard
    Task<Result<DocumentDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    // Audit
    Task<Result<PaginatedList<DocumentAuditEntryDto>>> SearchAuditEntriesAsync(
        PaginationRequest pagination, DocumentAuditSearchFilter filter, CancellationToken ct = default);

    // Preview
    Task<Result<DocumentPreviewInfoDto>> GetPreviewInfoAsync(
        DocumentPreviewRequest request, CancellationToken ct = default);
}
