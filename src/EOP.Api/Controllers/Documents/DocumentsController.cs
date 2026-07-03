using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Documents;
using EOP.Application.Documents.Models;
using EOP.Domain.Documents.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Documents;

[ApiController]
[Authorize]
[Route("api/documents")]
[Tags("Documents")]
public sealed class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentsController(IMediator mediator) => _mediator = mediator;

    // Catalog — categories

    [HttpGet("categories")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchCategories(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? keywords = null, CancellationToken ct = default)
        => (await _mediator.Send(new SearchDocumentCategoriesQuery(new PaginationRequest(pageNumber, pageSize), keywords), ct)).ToActionResult();

    [HttpGet("categories/{categoryId:guid}")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetCategoryById(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentCategoryByIdQuery(categoryId), ct)).ToActionResult();

    [HttpPost("categories")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateDocumentCategoryRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDocumentCategoryCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("categories/{categoryId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UpdateCategory(Guid categoryId, [FromBody] UpdateDocumentCategoryRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDocumentCategoryCommand(categoryId, body), ct)).ToActionResult();

    [HttpDelete("categories/{categoryId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> DeleteCategory(Guid categoryId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentCategoryCommand(categoryId), ct)).ToActionResult();

    // Catalog — types

    [HttpGet("types")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchTypes(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? keywords = null, CancellationToken ct = default)
        => (await _mediator.Send(new SearchDocumentTypesQuery(new PaginationRequest(pageNumber, pageSize), keywords), ct)).ToActionResult();

    [HttpGet("types/{typeId:guid}")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetTypeById(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentTypeByIdQuery(typeId), ct)).ToActionResult();

    [HttpPost("types")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CreateType([FromBody] CreateDocumentTypeRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDocumentTypeCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("types/{typeId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UpdateType(Guid typeId, [FromBody] UpdateDocumentTypeRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDocumentTypeCommand(typeId, body), ct)).ToActionResult();

    [HttpDelete("types/{typeId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> DeleteType(Guid typeId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentTypeCommand(typeId), ct)).ToActionResult();

    // Catalog — templates

    [HttpGet("templates")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchTemplates(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? keywords = null, CancellationToken ct = default)
        => (await _mediator.Send(new SearchDocumentTemplatesQuery(new PaginationRequest(pageNumber, pageSize), keywords), ct)).ToActionResult();

    [HttpGet("templates/{templateId:guid}")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetTemplateById(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentTemplateByIdQuery(templateId), ct)).ToActionResult();

    [HttpPost("templates")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateDocumentTemplateRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDocumentTemplateCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("templates/{templateId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UpdateTemplate(Guid templateId, [FromBody] UpdateDocumentTemplateRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDocumentTemplateCommand(templateId, body), ct)).ToActionResult();

    [HttpDelete("templates/{templateId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentTemplateCommand(templateId), ct)).ToActionResult();

    // Catalog — tags

    [HttpGet("tags")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchTags(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? keywords = null, CancellationToken ct = default)
        => (await _mediator.Send(new SearchDocumentTagsQuery(new PaginationRequest(pageNumber, pageSize), keywords), ct)).ToActionResult();

    [HttpPost("tags")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CreateTag([FromBody] CreateDocumentTagRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDocumentTagCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("tags/{tagId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> DeleteTag(Guid tagId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentTagCommand(tagId), ct)).ToActionResult();

    // Documents

    [HttpGet]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> Search(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? folderId = null, [FromQuery] Guid? categoryId = null, [FromQuery] Guid? typeId = null,
        [FromQuery] Guid? authorUserId = null, [FromQuery] Guid? ownerDepartmentId = null,
        [FromQuery] DocumentRelatedModule? relatedModule = null, [FromQuery] Guid? tagId = null,
        [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null,
        [FromQuery] string? keywords = null, CancellationToken ct = default)
    {
        var filter = new DocumentSearchFilter(folderId, categoryId, typeId, authorUserId, ownerDepartmentId, relatedModule, tagId, from, to, keywords);
        return (await _mediator.Send(new SearchDocumentsQuery(new PaginationRequest(pageNumber, pageSize), filter), ct)).ToActionResult();
    }

    [HttpGet("{documentId:guid}")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetById(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentByIdQuery(documentId), ct)).ToActionResult();

    [HttpPost("upload")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromQuery] Guid? folderId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] Guid? typeId = null,
        [FromQuery] DocumentRelatedModule relatedModule = DocumentRelatedModule.System,
        [FromQuery] string? relatedEntityType = null,
        [FromQuery] Guid? relatedEntityId = null,
        [FromQuery] string? keywords = null,
        [FromQuery] string? description = null,
        [FromQuery] string? tagNames = null,
        CancellationToken ct = default)
    {
        await using var stream = file.OpenReadStream();
        var tags = string.IsNullOrWhiteSpace(tagNames)
            ? null
            : tagNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var request = new UploadDocumentRequest(
            file.FileName, file.ContentType, stream, folderId, categoryId, typeId,
            relatedModule, relatedEntityType, relatedEntityId, keywords, null, description, tags);
        var result = await _mediator.Send(new UploadDocumentCommand(request), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("{documentId:guid}/metadata")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UpdateMetadata(Guid documentId, [FromBody] UpdateDocumentMetadataRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDocumentMetadataCommand(documentId, body), ct)).ToActionResult();

    [HttpDelete("{documentId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> Delete(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentCommand(documentId), ct)).ToActionResult();

    [HttpGet("{documentId:guid}/download")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> Download(Guid documentId, [FromQuery] int? version = null, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new DownloadDocumentQuery(documentId, version), ct);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    [HttpGet("{documentId:guid}/versions")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetVersions(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentVersionsQuery(documentId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/versions")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UploadVersion(
        Guid documentId, IFormFile file, [FromQuery] bool isMajorVersion = false, [FromQuery] string? comment = null, CancellationToken ct = default)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadDocumentVersionCommand(
            documentId, new UploadDocumentVersionRequest(file.FileName, file.ContentType, stream, isMajorVersion, comment)), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{documentId:guid}/versions/{versionNumber:int}/restore")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> RestoreVersion(
        Guid documentId, int versionNumber, [FromQuery] string? comment = null, CancellationToken ct = default)
    {
        var result = await _mediator.Send(
            new RestoreDocumentVersionCommand(documentId, new RestoreDocumentVersionRequest(versionNumber, comment)), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpGet("{documentId:guid}/versions/compare")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> CompareVersions(
        Guid documentId, [FromQuery] int leftVersion, [FromQuery] int rightVersion, CancellationToken ct = default)
    {
        var result = await _mediator.Send(
            new CompareDocumentVersionsQuery(documentId, new CompareDocumentVersionsRequest(leftVersion, rightVersion)), ct);
        return result.ToActionResult();
    }

    // Folders

    [HttpGet("folders")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchFolders(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? parentFolderId = null, [FromQuery] string? keywords = null, CancellationToken ct = default)
        => (await _mediator.Send(new SearchDocumentFoldersQuery(new PaginationRequest(pageNumber, pageSize), parentFolderId, keywords), ct)).ToActionResult();

    [HttpGet("folders/{folderId:guid}")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetFolderById(Guid folderId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentFolderByIdQuery(folderId), ct)).ToActionResult();

    [HttpPost("folders")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CreateFolder([FromBody] CreateDocumentFolderRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateDocumentFolderCommand(body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPut("folders/{folderId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> UpdateFolder(Guid folderId, [FromBody] UpdateDocumentFolderRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateDocumentFolderCommand(folderId, body), ct)).ToActionResult();

    [HttpDelete("folders/{folderId:guid}")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> DeleteFolder(Guid folderId, CancellationToken ct)
        => (await _mediator.Send(new DeleteDocumentFolderCommand(folderId), ct)).ToActionResult();

    // Checkout

    [HttpGet("{documentId:guid}/checkout")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetCheckoutState(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentCheckoutStateQuery(documentId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/checkout")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CheckOut(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new CheckOutDocumentCommand(documentId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/checkin")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> CheckIn(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new CheckInDocumentCommand(documentId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/lock")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> Lock(Guid documentId, [FromBody] LockDocumentRequest body, CancellationToken ct)
        => (await _mediator.Send(new LockDocumentCommand(documentId, body), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/unlock")]
    [RequirePermission("documents.manage")]
    public async Task<IActionResult> Unlock(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new UnlockDocumentCommand(documentId), ct)).ToActionResult();

    // Favorites & recent

    [HttpGet("favorites")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetFavorites([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new GetDocumentFavoritesQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/favorites")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> AddFavorite(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new AddDocumentFavoriteCommand(documentId), ct)).ToActionResult();

    [HttpDelete("{documentId:guid}/favorites")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> RemoveFavorite(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new RemoveDocumentFavoriteCommand(documentId), ct)).ToActionResult();

    [HttpGet("recent")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetRecent([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new GetRecentDocumentsQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    // Sharing

    [HttpPost("{documentId:guid}/share/internal")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> ShareInternal(Guid documentId, [FromBody] ShareDocumentInternalRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new ShareDocumentInternalCommand(documentId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{documentId:guid}/share/temporary")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> CreateTemporaryLink(Guid documentId, [FromBody] CreateTemporaryShareLinkRequest body, CancellationToken ct)
        => (await _mediator.Send(new CreateTemporaryShareLinkCommand(documentId, body), ct)).ToActionResult();

    [HttpDelete("share/{shareLinkId:guid}")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> RevokeShareLink(Guid shareLinkId, CancellationToken ct)
        => (await _mediator.Send(new RevokeShareLinkCommand(shareLinkId), ct)).ToActionResult();

    [HttpGet("{documentId:guid}/share")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetShareLinks(Guid documentId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new GetDocumentShareLinksQuery(documentId, new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    [HttpGet("shared-with-me")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetSharedWithMe([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => (await _mediator.Send(new GetSharedWithMeDocumentsQuery(new PaginationRequest(pageNumber, pageSize)), ct)).ToActionResult();

    [AllowAnonymous]
    [HttpGet("shared/download/{token}")]
    public async Task<IActionResult> DownloadShared(string token, CancellationToken ct)
    {
        var result = await _mediator.Send(new DownloadSharedDocumentQuery(token), ct);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    // Permissions

    [HttpGet("{documentId:guid}/permissions")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetPermissions(Guid documentId, CancellationToken ct)
        => (await _mediator.Send(new GetDocumentPermissionsQuery(documentId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/permissions/users")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> GrantUserPermission(Guid documentId, [FromBody] GrantDocumentUserPermissionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new GrantDocumentUserPermissionCommand(documentId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpPost("{documentId:guid}/permissions/roles")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> GrantRolePermission(Guid documentId, [FromBody] GrantDocumentRolePermissionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new GrantDocumentRolePermissionCommand(documentId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("permissions/{grantId:guid}")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> RevokePermission(Guid grantId, CancellationToken ct)
        => (await _mediator.Send(new RevokeDocumentPermissionCommand(grantId), ct)).ToActionResult();

    [HttpPost("{documentId:guid}/permissions/departments")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> GrantDepartmentPermission(Guid documentId, [FromBody] GrantDocumentDepartmentPermissionRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new GrantDocumentDepartmentPermissionCommand(documentId, body), ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToActionResult();
    }

    [HttpDelete("permissions/departments/{grantId:guid}")]
    [RequirePermission("documents.share")]
    public async Task<IActionResult> RevokeDepartmentGrant(Guid grantId, CancellationToken ct)
        => (await _mediator.Send(new RevokeDocumentDepartmentGrantCommand(grantId), ct)).ToActionResult();

    // Dashboard & audit

    [HttpGet("dashboard")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
        => (await _mediator.Send(new GetDocumentDashboardQuery(), ct)).ToActionResult();

    [HttpGet("audit")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> SearchAudit(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? storedFileId = null, [FromQuery] DocumentAuditAction? action = null,
        [FromQuery] Guid? performedByUserId = null,
        [FromQuery] DateTimeOffset? from = null, [FromQuery] DateTimeOffset? to = null,
        CancellationToken ct = default)
    {
        var filter = new DocumentAuditSearchFilter(storedFileId, action, performedByUserId, from, to);
        return (await _mediator.Send(new SearchDocumentAuditQuery(new PaginationRequest(pageNumber, pageSize), filter), ct)).ToActionResult();
    }

    // Preview

    [HttpGet("{documentId:guid}/preview")]
    [RequirePermission("documents.read")]
    public async Task<IActionResult> GetPreviewInfo(Guid documentId, [FromQuery] int? version = null, CancellationToken ct = default)
        => (await _mediator.Send(new GetDocumentPreviewInfoQuery(documentId, version), ct)).ToActionResult();
}
