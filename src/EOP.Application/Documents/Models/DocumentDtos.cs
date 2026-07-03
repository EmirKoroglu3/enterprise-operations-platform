using EOP.Domain.Documents.Enums;
using PreviewType = EOP.BuildingBlocks.Documents.DocumentPreviewType;

namespace EOP.Application.Documents.Models;

// Catalog — categories, types, templates, tags

public sealed record DocumentCategoryListItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record DocumentCategoryDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateDocumentCategoryRequest(string Code, string Name, string? Description = null);

public sealed record UpdateDocumentCategoryRequest(string Name, string? Description, bool IsActive);

public sealed record DocumentTypeListItemDto(
    Guid Id,
    string Code,
    string Name,
    string? AllowedExtensions,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record DocumentTypeDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string? AllowedExtensions,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateDocumentTypeRequest(
    string Code,
    string Name,
    string? Description = null,
    string? AllowedExtensions = null);

public sealed record UpdateDocumentTypeRequest(
    string Name,
    string? Description,
    string? AllowedExtensions,
    bool IsActive);

public sealed record DocumentTemplateListItemDto(
    Guid Id,
    string Code,
    string Name,
    Guid? DocumentTypeId,
    Guid? StoredFileId,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record DocumentTemplateDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid? DocumentTypeId,
    Guid? StoredFileId,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateDocumentTemplateRequest(
    string Code,
    string Name,
    string? Description = null,
    Guid? DocumentTypeId = null,
    Guid? StoredFileId = null);

public sealed record UpdateDocumentTemplateRequest(
    string Name,
    string? Description,
    Guid? DocumentTypeId,
    Guid? StoredFileId,
    bool IsActive);

public sealed record DocumentTagListItemDto(Guid Id, string Name, DateTimeOffset CreatedAt);

public sealed record CreateDocumentTagRequest(string Name);

// Documents

public sealed record DocumentSearchFilter(
    Guid? FolderId = null,
    Guid? CategoryId = null,
    Guid? TypeId = null,
    Guid? AuthorUserId = null,
    Guid? OwnerDepartmentId = null,
    DocumentRelatedModule? RelatedModule = null,
    Guid? TagId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

public sealed record DocumentListItemDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    int CurrentVersion,
    string VersionLabel,
    Guid? FolderId,
    Guid OwnerUserId,
    Guid? CategoryId,
    Guid? TypeId,
    DocumentCheckoutState CheckoutState,
    bool IsFavorite,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record DocumentDetailDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    int CurrentVersion,
    string VersionLabel,
    Guid? FolderId,
    DocumentMetadataDto Metadata,
    IReadOnlyList<DocumentVersionDto> Versions,
    IReadOnlyList<DocumentTagListItemDto> Tags,
    DocumentCheckoutDto? Checkout,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record DocumentMetadataDto(
    Guid Id,
    Guid OwnerUserId,
    Guid? AuthorUserId,
    Guid? OwnerDepartmentId,
    Guid? OwnerCompanyId,
    Guid? CategoryId,
    Guid? TypeId,
    DocumentRelatedModule RelatedModule,
    string? RelatedEntityType,
    Guid? RelatedEntityId,
    string? Keywords,
    string? CustomMetadataJson,
    string? Description);

public sealed record UpdateDocumentMetadataRequest(
    Guid? AuthorUserId,
    Guid? OwnerDepartmentId,
    Guid? OwnerCompanyId,
    Guid? CategoryId,
    Guid? TypeId,
    DocumentRelatedModule RelatedModule,
    string? RelatedEntityType,
    Guid? RelatedEntityId,
    string? Keywords,
    string? CustomMetadataJson,
    string? Description);

public sealed record UploadDocumentRequest(
    string FileName,
    string ContentType,
    Stream Content,
    Guid? FolderId = null,
    Guid? CategoryId = null,
    Guid? TypeId = null,
    DocumentRelatedModule RelatedModule = DocumentRelatedModule.System,
    string? RelatedEntityType = null,
    Guid? RelatedEntityId = null,
    string? Keywords = null,
    string? CustomMetadataJson = null,
    string? Description = null,
    IReadOnlyList<string>? TagNames = null);

public sealed record UploadDocumentVersionRequest(
    string FileName,
    string ContentType,
    Stream Content,
    bool IsMajorVersion = false,
    string? Comment = null);

public sealed record DocumentVersionDto(
    int VersionNumber,
    int MajorVersion,
    int MinorVersion,
    bool IsMajorVersion,
    string? Comment,
    string VersionLabel,
    long SizeInBytes,
    DateTimeOffset CreatedAt,
    Guid CreatedByUserId);

public sealed record RestoreDocumentVersionRequest(int VersionNumber, string? Comment = null);

public sealed record CompareDocumentVersionsRequest(int LeftVersionNumber, int RightVersionNumber);

public sealed record DocumentVersionCompareDto(
    DocumentVersionDto Left,
    DocumentVersionDto Right,
    bool SizeChanged,
    bool LabelChanged,
    long SizeDifferenceInBytes,
    string Summary);

public sealed record DocumentDownloadStatDto(
    Guid DocumentId,
    string FileName,
    int DownloadCount);

public sealed record DocumentDownloadDto(
    Stream Content,
    string FileName,
    string ContentType);

// Folders

public sealed record DocumentFolderListItemDto(
    Guid Id,
    string Name,
    string Path,
    Guid? ParentFolderId,
    DateTimeOffset CreatedAt);

public sealed record DocumentFolderDetailDto(
    Guid Id,
    string Name,
    string Path,
    Guid? ParentFolderId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record CreateDocumentFolderRequest(string Name, Guid? ParentFolderId = null);

public sealed record UpdateDocumentFolderRequest(string Name);

// Checkout

public sealed record DocumentCheckoutDto(
    Guid Id,
    DocumentCheckoutState State,
    Guid? CheckedOutByUserId,
    DateTimeOffset? CheckedOutAt,
    string? LockReason);

public sealed record LockDocumentRequest(string? Reason);

// Favorites & recent

public sealed record DocumentFavoriteDto(
    Guid Id,
    Guid StoredFileId,
    string FileName,
    string ContentType,
    DateTimeOffset FavoritedAt);

public sealed record DocumentRecentAccessDto(
    Guid Id,
    Guid StoredFileId,
    string FileName,
    string ContentType,
    DateTimeOffset AccessedAt);

// Sharing

public sealed record ShareDocumentInternalRequest(
    Guid SharedWithUserId,
    DateTimeOffset? ExpiresAt = null,
    int? MaxDownloads = null);

public sealed record CreateTemporaryShareLinkRequest(
    DateTimeOffset ExpiresAt,
    int? MaxDownloads = null);

public sealed record DocumentShareLinkDto(
    Guid Id,
    Guid StoredFileId,
    string Token,
    DateTimeOffset? ExpiresAt,
    int? MaxDownloads,
    int DownloadCount,
    DocumentShareLinkStatus Status,
    Guid SharedByUserId,
    Guid? SharedWithUserId,
    DateTimeOffset CreatedAt);

public sealed record SharedDocumentListItemDto(
    Guid ShareLinkId,
    Guid StoredFileId,
    string FileName,
    string ContentType,
    Guid SharedByUserId,
    DateTimeOffset? ExpiresAt,
    DocumentShareLinkStatus Status,
    DateTimeOffset SharedAt);

// Permissions

public sealed record DocumentPermissionGrantDto(
    Guid Id,
    Guid? UserId,
    Guid? RoleId,
    string Permission);

public sealed record DocumentDepartmentGrantDto(
    Guid Id,
    Guid DepartmentId,
    DocumentPermissionLevel PermissionLevel);

public sealed record DocumentPermissionsDto(
    IReadOnlyList<DocumentPermissionGrantDto> UserAndRoleGrants,
    IReadOnlyList<DocumentDepartmentGrantDto> DepartmentGrants);

public sealed record GrantDocumentUserPermissionRequest(Guid UserId, string Permission);

public sealed record GrantDocumentRolePermissionRequest(Guid RoleId, string Permission);

public sealed record GrantDocumentDepartmentPermissionRequest(
    Guid DepartmentId,
    DocumentPermissionLevel PermissionLevel);

// Dashboard

public sealed record DocumentDashboardDto(
    int TotalDocuments,
    int TotalFolders,
    int CheckedOutCount,
    int SharedLinksActive,
    int FavoritesCount,
    int RecentAccessCount,
    long TotalStorageBytes,
    IReadOnlyList<DocumentListItemDto> RecentDocuments,
    IReadOnlyList<DocumentDownloadStatDto> MostDownloaded,
    IReadOnlyList<DocumentAuditEntryDto> RecentAudit,
    IReadOnlyList<DocumentAuditEntryDto> VersionActivity);

// Audit

public sealed record DocumentAuditEntryDto(
    Guid Id,
    Guid StoredFileId,
    DocumentAuditAction Action,
    string? DetailsJson,
    Guid PerformedByUserId,
    DateTimeOffset PerformedAt);

public sealed record DocumentAuditSearchFilter(
    Guid? StoredFileId = null,
    DocumentAuditAction? Action = null,
    Guid? PerformedByUserId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null);

// Preview

public sealed record DocumentPreviewInfoDto(
    Guid DocumentId,
    int? VersionNumber,
    PreviewType PreviewType,
    string ContentType,
    bool IsSupported,
    string? Message);
