using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Documents;
using EOP.Application.Documents.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Documents;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Storage;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Documents.Entities;
using EOP.Domain.Documents.Enums;
using EOP.Domain.Identity.Entities;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Documents;

internal sealed class DocumentService : IDocumentService
{
    private const string ReadPermission = "documents.read";
    private const string ManagePermission = "documents.manage";
    private const string SharePermission = "documents.share";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly IDocumentStorageProvider _storageProvider;
    private readonly IDocumentPreviewService _previewService;

    public DocumentService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        IDocumentStorageProvider storageProvider,
        IDocumentPreviewService previewService)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
        _storageProvider = storageProvider;
        _previewService = previewService;
    }

    // Categories

    public async Task<Result<PaginatedList<DocumentCategoryListItemDto>>> SearchCategoriesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentCategoryListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentCategoryListItemDto>>();

        var query = _dbContext.DocumentCategories.AsNoTracking().Where(c => c.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(c => EF.Functions.ILike(c.Name, $"%{kw}%") || EF.Functions.ILike(c.Code, $"%{kw}%"));
        }

        return Result.Success(await query.OrderBy(c => c.Name)
            .Select(c => new DocumentCategoryListItemDto(c.Id, c.Code, c.Name, c.IsActive, c.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentCategoryDetailDto>> GetCategoryByIdAsync(Guid categoryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentCategoryDetailDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentCategoryDetailDto>();

        var category = await _dbContext.DocumentCategories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);
        if (category is null)
            return Result.Failure<DocumentCategoryDetailDto>(Error.NotFound("Documents.CategoryNotFound", "Category was not found."));

        return Result.Success(new DocumentCategoryDetailDto(
            category.Id, category.Code, category.Name, category.Description, category.IsActive,
            category.CreatedAt, category.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateCategoryAsync(CreateDocumentCategoryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.DocumentCategories.AnyAsync(c => c.TenantId == tenantId && c.Code == code, ct))
            return Result.Failure<Guid>(Error.Conflict("Documents.CategoryCodeExists", "Category code already exists."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = DocumentCategoryDefinition.Create(tenantId, request.Code, request.Name, userId, now, request.Description);
            await _dbContext.DocumentCategories.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateCategoryAsync(Guid categoryId, UpdateDocumentCategoryRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var category = await _dbContext.DocumentCategories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);
        if (category is null)
            return Result.Failure(Error.NotFound("Documents.CategoryNotFound", "Category was not found."));

        try
        {
            category.Update(request.Name, request.Description, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var category = await _dbContext.DocumentCategories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);
        if (category is null)
            return Result.Failure(Error.NotFound("Documents.CategoryNotFound", "Category was not found."));

        category.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Types

    public async Task<Result<PaginatedList<DocumentTypeListItemDto>>> SearchTypesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentTypeListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentTypeListItemDto>>();

        var query = _dbContext.DocumentTypes.AsNoTracking().Where(t => t.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(t => EF.Functions.ILike(t.Name, $"%{kw}%") || EF.Functions.ILike(t.Code, $"%{kw}%"));
        }

        return Result.Success(await query.OrderBy(t => t.Name)
            .Select(t => new DocumentTypeListItemDto(t.Id, t.Code, t.Name, t.AllowedExtensions, t.IsActive, t.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentTypeDetailDto>> GetTypeByIdAsync(Guid typeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentTypeDetailDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentTypeDetailDto>();

        var type = await _dbContext.DocumentTypes.AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (type is null)
            return Result.Failure<DocumentTypeDetailDto>(Error.NotFound("Documents.TypeNotFound", "Type was not found."));

        return Result.Success(new DocumentTypeDetailDto(
            type.Id, type.Code, type.Name, type.Description, type.AllowedExtensions, type.IsActive,
            type.CreatedAt, type.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateTypeAsync(CreateDocumentTypeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.DocumentTypes.AnyAsync(t => t.TenantId == tenantId && t.Code == code, ct))
            return Result.Failure<Guid>(Error.Conflict("Documents.TypeCodeExists", "Type code already exists."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = DocumentTypeDefinition.Create(
                tenantId, request.Code, request.Name, userId, now, request.Description, request.AllowedExtensions);
            await _dbContext.DocumentTypes.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTypeAsync(Guid typeId, UpdateDocumentTypeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var type = await _dbContext.DocumentTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (type is null)
            return Result.Failure(Error.NotFound("Documents.TypeNotFound", "Type was not found."));

        try
        {
            type.Update(request.Name, request.Description, request.AllowedExtensions, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteTypeAsync(Guid typeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var type = await _dbContext.DocumentTypes.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == typeId, ct);
        if (type is null)
            return Result.Failure(Error.NotFound("Documents.TypeNotFound", "Type was not found."));

        type.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Templates

    public async Task<Result<PaginatedList<DocumentTemplateListItemDto>>> SearchTemplatesAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentTemplateListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentTemplateListItemDto>>();

        var query = _dbContext.DocumentTemplates.AsNoTracking().Where(t => t.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(t => EF.Functions.ILike(t.Name, $"%{kw}%") || EF.Functions.ILike(t.Code, $"%{kw}%"));
        }

        return Result.Success(await query.OrderBy(t => t.Name)
            .Select(t => new DocumentTemplateListItemDto(t.Id, t.Code, t.Name, t.DocumentTypeId, t.StoredFileId, t.IsActive, t.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentTemplateDetailDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentTemplateDetailDto>();

        var template = await _dbContext.DocumentTemplates.AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (template is null)
            return Result.Failure<DocumentTemplateDetailDto>(Error.NotFound("Documents.TemplateNotFound", "Template was not found."));

        return Result.Success(new DocumentTemplateDetailDto(
            template.Id, template.Code, template.Name, template.Description, template.DocumentTypeId,
            template.StoredFileId, template.IsActive, template.CreatedAt, template.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateTemplateAsync(CreateDocumentTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        var code = request.Code.Trim().ToLowerInvariant();
        if (await _dbContext.DocumentTemplates.AnyAsync(t => t.TenantId == tenantId && t.Code == code, ct))
            return Result.Failure<Guid>(Error.Conflict("Documents.TemplateCodeExists", "Template code already exists."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = DocumentTemplateDefinition.Create(
                tenantId, request.Code, request.Name, userId, now,
                request.Description, request.DocumentTypeId, request.StoredFileId);
            await _dbContext.DocumentTemplates.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTemplateAsync(Guid templateId, UpdateDocumentTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var template = await _dbContext.DocumentTemplates.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (template is null)
            return Result.Failure(Error.NotFound("Documents.TemplateNotFound", "Template was not found."));

        try
        {
            template.Update(request.Name, request.Description, request.DocumentTypeId, request.StoredFileId, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var template = await _dbContext.DocumentTemplates.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (template is null)
            return Result.Failure(Error.NotFound("Documents.TemplateNotFound", "Template was not found."));

        template.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Tags

    public async Task<Result<PaginatedList<DocumentTagListItemDto>>> SearchTagsAsync(
        PaginationRequest pagination, string? keywords = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentTagListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentTagListItemDto>>();

        var query = _dbContext.DocumentTags.AsNoTracking().Where(t => t.TenantId == tenantId);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(t => EF.Functions.ILike(t.Name, $"%{kw}%"));
        }

        return Result.Success(await query.OrderBy(t => t.Name)
            .Select(t => new DocumentTagListItemDto(t.Id, t.Name, t.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<Guid>> CreateTagAsync(CreateDocumentTagRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        var normalized = request.Name.Trim().ToLowerInvariant();
        if (await _dbContext.DocumentTags.AnyAsync(t => t.TenantId == tenantId && t.NormalizedName == normalized, ct))
            return Result.Failure<Guid>(Error.Conflict("Documents.TagExists", "Tag already exists."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var entity = DocumentTagDefinition.Create(tenantId, request.Name, userId, now);
            await _dbContext.DocumentTags.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteTagAsync(Guid tagId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var tag = await _dbContext.DocumentTags.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == tagId, ct);
        if (tag is null)
            return Result.Failure(Error.NotFound("Documents.TagNotFound", "Tag was not found."));

        tag.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Documents

    public async Task<Result<PaginatedList<DocumentListItemDto>>> SearchDocumentsAsync(
        PaginationRequest pagination, DocumentSearchFilter filter, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentListItemDto>>();

        var canManage = await HasManageAccessAsync(userId, tenantId, ct);
        var userDeptIds = await GetUserDepartmentIdsAsync(tenantId, userId, ct);
        var userRoleIds = await GetUserRoleIdsAsync(tenantId, userId, ct);

        var query = from file in _dbContext.StoredFiles.AsNoTracking()
                    join meta in _dbContext.DocumentMetadataEntries.AsNoTracking() on file.Id equals meta.StoredFileId
                    where file.TenantId == tenantId
                    select new { file, meta };

        if (!canManage)
        {
            query = query.Where(x =>
                x.meta.OwnerUserId == userId ||
                _dbContext.FileAccessGrants.Any(g =>
                    g.TenantId == tenantId && g.StoredFileId == x.file.Id &&
                    (g.UserId == userId || (g.RoleId != null && userRoleIds.Contains(g.RoleId.Value)))) ||
                _dbContext.DocumentDepartmentGrants.Any(dg =>
                    dg.TenantId == tenantId && dg.StoredFileId == x.file.Id &&
                    userDeptIds.Contains(dg.DepartmentId)) ||
                _dbContext.DocumentShareLinks.Any(s =>
                    s.TenantId == tenantId && s.StoredFileId == x.file.Id &&
                    s.SharedWithUserId == userId && s.Status == DocumentShareLinkStatus.Active));
        }

        if (filter.FolderId.HasValue)
            query = query.Where(x => x.file.FolderId == filter.FolderId);
        if (filter.CategoryId.HasValue)
            query = query.Where(x => x.meta.CategoryId == filter.CategoryId);
        if (filter.TypeId.HasValue)
            query = query.Where(x => x.meta.TypeId == filter.TypeId);
        if (filter.AuthorUserId.HasValue)
            query = query.Where(x => x.meta.AuthorUserId == filter.AuthorUserId);
        if (filter.OwnerDepartmentId.HasValue)
            query = query.Where(x => x.meta.OwnerDepartmentId == filter.OwnerDepartmentId);
        if (filter.RelatedModule.HasValue)
            query = query.Where(x => x.meta.RelatedModule == filter.RelatedModule);
        if (filter.From.HasValue)
            query = query.Where(x => x.file.CreatedAt >= filter.From);
        if (filter.To.HasValue)
            query = query.Where(x => x.file.CreatedAt <= filter.To);
        if (filter.TagId.HasValue)
        {
            query = query.Where(x => _dbContext.DocumentTagAssignments.Any(a =>
                a.TenantId == tenantId && a.StoredFileId == x.file.Id && a.TagId == filter.TagId));
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(x =>
                EF.Functions.ILike(x.file.FileName, $"%{kw}%") ||
                (x.meta.Keywords != null && EF.Functions.ILike(x.meta.Keywords, $"%{kw}%")) ||
                (x.meta.Description != null && EF.Functions.ILike(x.meta.Description, $"%{kw}%")) ||
                _dbContext.DocumentTagAssignments.Any(a =>
                    a.TenantId == tenantId && a.StoredFileId == x.file.Id &&
                    _dbContext.DocumentTags.Any(t => t.Id == a.TagId && EF.Functions.ILike(t.Name, $"%{kw}%"))));
        }

        var projected = query.OrderByDescending(x => x.file.CreatedAt).Select(x => new DocumentListItemDto(
            x.file.Id,
            x.file.FileName,
            x.file.ContentType,
            x.file.SizeInBytes,
            x.file.CurrentVersion,
            "1.0",
            x.file.FolderId,
            x.meta.OwnerUserId,
            x.meta.CategoryId,
            x.meta.TypeId,
            DocumentCheckoutState.Available,
            _dbContext.DocumentFavorites.Any(f => f.TenantId == tenantId && f.UserId == userId && f.StoredFileId == x.file.Id),
            x.file.CreatedAt,
            x.file.UpdatedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentDetailDto>> GetDocumentByIdAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentDetailDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentDetailDto>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<DocumentDetailDto>();

        var detail = await LoadDocumentDetailAsync(tenantId, userId, documentId, ct);
        if (detail is null)
            return Result.Failure<DocumentDetailDto>(Error.NotFound("Documents.NotFound", "Document was not found."));

        await RecordRecentAccessAsync(tenantId, userId, documentId, ct);
        return Result.Success(detail);
    }

    public async Task<Result<Guid>> UploadDocumentAsync(UploadDocumentRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var reference = await _storageProvider.UploadAsync(
                new FileUploadRequest(request.FileName, request.ContentType, request.Content, request.FolderId?.ToString()),
                ct);

            var file = StoredFile.Create(
                tenantId, request.FileName, request.ContentType, reference.SizeInBytes,
                reference.Key, userId, now, request.FolderId);

            var metadata = DocumentMetadata.Create(
                tenantId, file.Id, userId, userId, now,
                categoryId: request.CategoryId, typeId: request.TypeId,
                relatedModule: request.RelatedModule,
                relatedEntityType: request.RelatedEntityType, relatedEntityId: request.RelatedEntityId,
                keywords: request.Keywords, customMetadataJson: request.CustomMetadataJson,
                description: request.Description);

            var checkout = DocumentCheckout.Create(tenantId, file.Id, userId, now);

            await _dbContext.StoredFiles.AddAsync(file, ct);
            await _dbContext.DocumentMetadataEntries.AddAsync(metadata, ct);
            await _dbContext.DocumentCheckouts.AddAsync(checkout, ct);

            if (request.TagNames is { Count: > 0 })
            {
                await AssignTagsAsync(tenantId, file.Id, request.TagNames, userId, now, ct);
            }

            await LogAuditAsync(tenantId, file.Id, DocumentAuditAction.Upload, userId, now, null, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(file.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateDocumentMetadataAsync(
        Guid documentId, UpdateDocumentMetadataRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied();

        var metadata = await _dbContext.DocumentMetadataEntries
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.StoredFileId == documentId, ct);
        if (metadata is null)
            return Result.Failure(Error.NotFound("Documents.NotFound", "Document metadata was not found."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            metadata.Update(
                request.AuthorUserId, request.OwnerDepartmentId, request.OwnerCompanyId,
                request.CategoryId, request.TypeId, request.RelatedModule,
                request.RelatedEntityType, request.RelatedEntityId,
                request.Keywords, request.CustomMetadataJson, request.Description,
                userId, now);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Edit, userId, now, null, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct) && !await HasManageAccessAsync(userId, tenantId, ct))
            return AccessDenied();

        var file = await _dbContext.StoredFiles.FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure(Error.NotFound("Documents.NotFound", "Document was not found."));

        var now = _dateTimeProvider.UtcNow;
        file.SoftDelete(userId, now);
        await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Delete, userId, now, null, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<DocumentDownloadDto>> DownloadDocumentAsync(
        Guid documentId, int? version = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentDownloadDto>();
        if (!await CanDownloadDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<DocumentDownloadDto>();

        var file = await _dbContext.StoredFiles.Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure<DocumentDownloadDto>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var storageKey = file.StorageKey;
        long size = file.SizeInBytes;
        if (version.HasValue)
        {
            var fileVersion = file.Versions.FirstOrDefault(v => v.VersionNumber == version.Value);
            if (fileVersion is null)
                return Result.Failure<DocumentDownloadDto>(Error.NotFound("Documents.VersionNotFound", "Version was not found."));
            storageKey = fileVersion.StorageKey;
            size = fileVersion.SizeInBytes;
        }

        var reference = new StoredFileReference("local", storageKey, file.FileName, file.ContentType, size, FileStorageProvider.Local);
        var stream = await _storageProvider.DownloadAsync(reference, ct);
        var now = _dateTimeProvider.UtcNow;
        await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Download, userId, now, null, ct);
        await RecordRecentAccessAsync(tenantId, userId, documentId, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(new DocumentDownloadDto(stream, file.FileName, file.ContentType));
    }

    public async Task<Result<IReadOnlyList<DocumentVersionDto>>> GetVersionsAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<DocumentVersionDto>>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<IReadOnlyList<DocumentVersionDto>>();

        var file = await _dbContext.StoredFiles.Include(f => f.Versions).AsNoTracking()
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure<IReadOnlyList<DocumentVersionDto>>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var versions = file.Versions.OrderByDescending(v => v.VersionNumber).Select(MapVersion).ToList();
        return Result.Success<IReadOnlyList<DocumentVersionDto>>(versions);
    }

    public async Task<Result<int>> UploadVersionAsync(
        Guid documentId, UploadDocumentVersionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<int>();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<int>();

        var checkout = await _dbContext.DocumentCheckouts
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is not null && checkout.State == DocumentCheckoutState.CheckedOut && checkout.CheckedOutByUserId != userId)
            return Result.Failure<int>(Error.Conflict("Documents.CheckedOut", "Document is checked out by another user."));
        if (checkout is not null && checkout.State == DocumentCheckoutState.Locked)
            return Result.Failure<int>(Error.Conflict("Documents.Locked", "Document is locked."));

        var file = await _dbContext.StoredFiles.Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure<int>(Error.NotFound("Documents.NotFound", "Document was not found."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var reference = await _storageProvider.UploadAsync(
                new FileUploadRequest(request.FileName, request.ContentType, request.Content, file.FolderId?.ToString()), ct);
            var version = file.AddVersion(reference.Key, reference.SizeInBytes, userId, now, request.IsMajorVersion, request.Comment);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.VersionChange, userId, now,
                JsonSerializer.Serialize(new { version.VersionNumber, version.VersionLabel }), ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(version.VersionNumber);
        }
        catch (DomainException ex)
        {
            return Result.Failure<int>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result<int>> RestoreVersionAsync(
        Guid documentId, RestoreDocumentVersionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<int>();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<int>();

        var checkout = await _dbContext.DocumentCheckouts
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is not null && checkout.State == DocumentCheckoutState.CheckedOut && checkout.CheckedOutByUserId != userId)
            return Result.Failure<int>(Error.Conflict("Documents.CheckedOut", "Document is checked out by another user."));
        if (checkout is not null && checkout.State == DocumentCheckoutState.Locked)
            return Result.Failure<int>(Error.Conflict("Documents.Locked", "Document is locked."));

        var file = await _dbContext.StoredFiles.Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure<int>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var sourceVersion = file.Versions.FirstOrDefault(v => v.VersionNumber == request.VersionNumber);
        if (sourceVersion is null)
            return Result.Failure<int>(Error.NotFound("Documents.VersionNotFound", "Version was not found."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var reference = new StoredFileReference(
                "local", sourceVersion.StorageKey, file.FileName, file.ContentType, sourceVersion.SizeInBytes, FileStorageProvider.Local);
            await using var content = await _storageProvider.DownloadAsync(reference, ct);
            var uploadReference = await _storageProvider.UploadAsync(
                new FileUploadRequest(file.FileName, file.ContentType, content, file.FolderId?.ToString()), ct);
            var comment = string.IsNullOrWhiteSpace(request.Comment)
                ? $"Restored from v{sourceVersion.VersionLabel}"
                : request.Comment.Trim();
            var version = file.AddVersion(uploadReference.Key, uploadReference.SizeInBytes, userId, now, false, comment);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Restore, userId, now,
                JsonSerializer.Serialize(new { sourceVersion = sourceVersion.VersionNumber, newVersion = version.VersionNumber }), ct);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.VersionChange, userId, now,
                JsonSerializer.Serialize(new { version.VersionNumber, version.VersionLabel, restored = true }), ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(version.VersionNumber);
        }
        catch (DomainException ex)
        {
            return Result.Failure<int>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result<DocumentVersionCompareDto>> CompareVersionsAsync(
        Guid documentId, CompareDocumentVersionsRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentVersionCompareDto>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<DocumentVersionCompareDto>();

        var file = await _dbContext.StoredFiles.Include(f => f.Versions).AsNoTracking()
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null)
            return Result.Failure<DocumentVersionCompareDto>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var left = file.Versions.FirstOrDefault(v => v.VersionNumber == request.LeftVersionNumber);
        var right = file.Versions.FirstOrDefault(v => v.VersionNumber == request.RightVersionNumber);
        if (left is null || right is null)
            return Result.Failure<DocumentVersionCompareDto>(Error.NotFound("Documents.VersionNotFound", "One or both versions were not found."));

        var leftDto = MapVersion(left);
        var rightDto = MapVersion(right);
        var sizeChanged = left.SizeInBytes != right.SizeInBytes;
        var labelChanged = left.VersionLabel != right.VersionLabel;
        var sizeDiff = right.SizeInBytes - left.SizeInBytes;
        var summary = sizeChanged
            ? $"Size changed by {sizeDiff:+#;-#;0} bytes between v{left.VersionLabel} and v{right.VersionLabel}."
            : $"No size change between v{left.VersionLabel} and v{right.VersionLabel}.";

        return Result.Success(new DocumentVersionCompareDto(leftDto, rightDto, sizeChanged, labelChanged, sizeDiff, summary));
    }

    // Folders

    public async Task<Result<PaginatedList<DocumentFolderListItemDto>>> SearchFoldersAsync(
        PaginationRequest pagination, Guid? parentFolderId = null, string? keywords = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentFolderListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentFolderListItemDto>>();

        var query = _dbContext.FileFolders.AsNoTracking().Where(f => f.TenantId == tenantId);
        query = parentFolderId.HasValue
            ? query.Where(f => f.ParentFolderId == parentFolderId)
            : query.Where(f => f.ParentFolderId == null);

        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            query = query.Where(f => EF.Functions.ILike(f.Name, $"%{kw}%"));
        }

        return Result.Success(await query.OrderBy(f => f.Name)
            .Select(f => new DocumentFolderListItemDto(f.Id, f.Name, f.Path, f.ParentFolderId, f.CreatedAt))
            .ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentFolderDetailDto>> GetFolderByIdAsync(Guid folderId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentFolderDetailDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentFolderDetailDto>();

        var folder = await _dbContext.FileFolders.AsNoTracking()
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == folderId, ct);
        if (folder is null)
            return Result.Failure<DocumentFolderDetailDto>(Error.NotFound("Documents.FolderNotFound", "Folder was not found."));

        return Result.Success(new DocumentFolderDetailDto(folder.Id, folder.Name, folder.Path, folder.ParentFolderId, folder.CreatedAt, folder.UpdatedAt));
    }

    public async Task<Result<Guid>> CreateFolderAsync(CreateDocumentFolderRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied<Guid>();

        string? parentPath = null;
        if (request.ParentFolderId.HasValue)
        {
            var parent = await _dbContext.FileFolders.FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == request.ParentFolderId, ct);
            if (parent is null)
                return Result.Failure<Guid>(Error.NotFound("Documents.FolderNotFound", "Parent folder was not found."));
            parentPath = parent.Path;
        }

        try
        {
            var now = _dateTimeProvider.UtcNow;
            var folder = FileFolder.Create(tenantId, request.Name, userId, now, request.ParentFolderId, parentPath);
            await _dbContext.FileFolders.AddAsync(folder, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(folder.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public Task<Result> UpdateFolderAsync(Guid folderId, UpdateDocumentFolderRequest request, CancellationToken ct = default) =>
        Task.FromResult(Result.Failure(Error.Validation("Documents.FolderRenameNotSupported", "Folder rename is not supported.")));

    public async Task<Result> DeleteFolderAsync(Guid folderId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var folder = await _dbContext.FileFolders.FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == folderId, ct);
        if (folder is null)
            return Result.Failure(Error.NotFound("Documents.FolderNotFound", "Folder was not found."));

        var hasChildren = await _dbContext.FileFolders.AnyAsync(f => f.TenantId == tenantId && f.ParentFolderId == folderId, ct);
        var hasFiles = await _dbContext.StoredFiles.AnyAsync(f => f.TenantId == tenantId && f.FolderId == folderId, ct);
        if (hasChildren || hasFiles)
            return Result.Failure(Error.Conflict("Documents.FolderNotEmpty", "Folder is not empty."));

        folder.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Checkout

    public async Task<Result<DocumentCheckoutDto>> GetCheckoutStateAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentCheckoutDto>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<DocumentCheckoutDto>();

        var checkout = await _dbContext.DocumentCheckouts.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is null)
            return Result.Success(new DocumentCheckoutDto(Guid.Empty, DocumentCheckoutState.Available, null, null, null));

        return Result.Success(MapCheckout(checkout));
    }

    public async Task<Result> CheckOutDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied();

        var checkout = await GetOrCreateCheckoutAsync(tenantId, documentId, userId, ct);
        try
        {
            var now = _dateTimeProvider.UtcNow;
            checkout.CheckOut(userId, now, userId);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Checkout, userId, now, null, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> CheckInDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await CanEditDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied();

        var checkout = await _dbContext.DocumentCheckouts
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is null)
            return Result.Failure(Error.NotFound("Documents.CheckoutNotFound", "Checkout record was not found."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            checkout.CheckIn(userId, now, userId);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Checkin, userId, now, null, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> LockDocumentAsync(Guid documentId, LockDocumentRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var checkout = await GetOrCreateCheckoutAsync(tenantId, documentId, userId, ct);
        try
        {
            var now = _dateTimeProvider.UtcNow;
            checkout.Lock(request.Reason, userId, now);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Lock, userId, now, request.Reason, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    public async Task<Result> UnlockDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasManageAccessAsync(userId, tenantId, ct))
            return ManageAccessDenied();

        var checkout = await _dbContext.DocumentCheckouts
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is null)
            return Result.Failure(Error.NotFound("Documents.CheckoutNotFound", "Checkout record was not found."));

        try
        {
            var now = _dateTimeProvider.UtcNow;
            checkout.Unlock(userId, now);
            await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Unlock, userId, now, null, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Documents.Invalid", ex.Message));
        }
    }

    // Favorites

    public async Task<Result<PaginatedList<DocumentFavoriteDto>>> GetFavoritesAsync(
        PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentFavoriteDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentFavoriteDto>>();

        var query = from fav in _dbContext.DocumentFavorites.AsNoTracking()
                    join file in _dbContext.StoredFiles.AsNoTracking() on fav.StoredFileId equals file.Id
                    where fav.TenantId == tenantId && fav.UserId == userId
                    orderby fav.CreatedAt descending
                    select new DocumentFavoriteDto(fav.Id, file.Id, file.FileName, file.ContentType, fav.CreatedAt);

        return Result.Success(await query.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result> AddFavoriteAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied();

        if (await _dbContext.DocumentFavorites.AnyAsync(f => f.TenantId == tenantId && f.UserId == userId && f.StoredFileId == documentId, ct))
            return Result.Success();

        var now = _dateTimeProvider.UtcNow;
        await _dbContext.DocumentFavorites.AddAsync(DocumentFavorite.Create(tenantId, userId, documentId, userId, now), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RemoveFavoriteAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();

        var favorite = await _dbContext.DocumentFavorites
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.UserId == userId && f.StoredFileId == documentId, ct);
        if (favorite is null)
            return Result.Success();

        favorite.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Recent

    public async Task<Result<PaginatedList<DocumentRecentAccessDto>>> GetRecentDocumentsAsync(
        PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentRecentAccessDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentRecentAccessDto>>();

        var query = from recent in _dbContext.DocumentRecentAccesses.AsNoTracking()
                    join file in _dbContext.StoredFiles.AsNoTracking() on recent.StoredFileId equals file.Id
                    where recent.TenantId == tenantId && recent.UserId == userId
                    orderby recent.AccessedAt descending
                    select new DocumentRecentAccessDto(recent.Id, file.Id, file.FileName, file.ContentType, recent.AccessedAt);

        return Result.Success(await query.ToPaginatedListAsync(pagination, ct));
    }

    // Sharing

    public async Task<Result<Guid>> ShareInternalAsync(
        Guid documentId, ShareDocumentInternalRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await CanShareDocumentAsync(tenantId, userId, documentId, ct))
            return ShareAccessDenied<Guid>();

        if (!await _dbContext.StoredFiles.AnyAsync(f => f.TenantId == tenantId && f.Id == documentId, ct))
            return Result.Failure<Guid>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var now = _dateTimeProvider.UtcNow;
        var link = DocumentShareLink.CreateInternal(
            tenantId, documentId, userId, request.SharedWithUserId, userId, now,
            request.ExpiresAt, request.MaxDownloads);
        await _dbContext.DocumentShareLinks.AddAsync(link, ct);
        await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Share, userId, now,
            JsonSerializer.Serialize(new { request.SharedWithUserId, Type = "internal" }), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(link.Id);
    }

    public async Task<Result<DocumentShareLinkDto>> CreateTemporaryShareLinkAsync(
        Guid documentId, CreateTemporaryShareLinkRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentShareLinkDto>();
        if (!await CanShareDocumentAsync(tenantId, userId, documentId, ct))
            return ShareAccessDenied<DocumentShareLinkDto>();

        if (!await _dbContext.StoredFiles.AnyAsync(f => f.TenantId == tenantId && f.Id == documentId, ct))
            return Result.Failure<DocumentShareLinkDto>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var now = _dateTimeProvider.UtcNow;
        var link = DocumentShareLink.CreateTemporary(tenantId, documentId, userId, userId, now, request.ExpiresAt, request.MaxDownloads);
        await _dbContext.DocumentShareLinks.AddAsync(link, ct);
        await LogAuditAsync(tenantId, documentId, DocumentAuditAction.Share, userId, now,
            JsonSerializer.Serialize(new { Type = "temporary", request.ExpiresAt }), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(MapShareLink(link));
    }

    public async Task<Result> RevokeShareLinkAsync(Guid shareLinkId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasShareAccessAsync(userId, tenantId, ct))
            return ShareAccessDenied();

        var link = await _dbContext.DocumentShareLinks.FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == shareLinkId, ct);
        if (link is null)
            return Result.Failure(Error.NotFound("Documents.ShareLinkNotFound", "Share link was not found."));

        link.Revoke(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<DocumentShareLinkDto>>> GetShareLinksAsync(
        Guid documentId, PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentShareLinkDto>>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<PaginatedList<DocumentShareLinkDto>>();

        var query = _dbContext.DocumentShareLinks.AsNoTracking()
            .Where(s => s.TenantId == tenantId && s.StoredFileId == documentId)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new DocumentShareLinkDto(
                s.Id, s.StoredFileId, s.Token, s.ExpiresAt, s.MaxDownloads, s.DownloadCount,
                s.Status, s.SharedByUserId, s.SharedWithUserId, s.CreatedAt));

        return Result.Success(await query.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<PaginatedList<SharedDocumentListItemDto>>> GetSharedWithMeAsync(
        PaginationRequest pagination, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<SharedDocumentListItemDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<SharedDocumentListItemDto>>();

        var query = from link in _dbContext.DocumentShareLinks.AsNoTracking()
                    join file in _dbContext.StoredFiles.AsNoTracking() on link.StoredFileId equals file.Id
                    where link.TenantId == tenantId && link.SharedWithUserId == userId &&
                          link.Status == DocumentShareLinkStatus.Active
                    orderby link.CreatedAt descending
                    select new SharedDocumentListItemDto(
                        link.Id, file.Id, file.FileName, file.ContentType,
                        link.SharedByUserId, link.ExpiresAt, link.Status, link.CreatedAt);

        return Result.Success(await query.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentDownloadDto>> DownloadViaShareTokenAsync(string token, CancellationToken ct = default)
    {
        var now = _dateTimeProvider.UtcNow;
        var link = await _dbContext.DocumentShareLinks
            .FirstOrDefaultAsync(s => s.Token == token, ct);
        if (link is null || !link.IsValid(now))
            return Result.Failure<DocumentDownloadDto>(Error.NotFound("Documents.ShareLinkInvalid", "Share link is invalid or expired."));

        var file = await _dbContext.StoredFiles.FirstOrDefaultAsync(f => f.TenantId == link.TenantId && f.Id == link.StoredFileId, ct);
        if (file is null)
            return Result.Failure<DocumentDownloadDto>(Error.NotFound("Documents.NotFound", "Document was not found."));

        var reference = new StoredFileReference("local", file.StorageKey, file.FileName, file.ContentType, file.SizeInBytes, FileStorageProvider.Local);
        var stream = await _storageProvider.DownloadAsync(reference, ct);
        link.RecordDownload(now, link.SharedByUserId);
        await LogAuditAsync(link.TenantId, file.Id, DocumentAuditAction.Download, link.SharedByUserId, now,
            JsonSerializer.Serialize(new { ViaShareToken = true }), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(new DocumentDownloadDto(stream, file.FileName, file.ContentType));
    }

    public async Task<Result<DocumentPermissionsDto>> GetDocumentPermissionsAsync(Guid documentId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentPermissionsDto>();
        if (!await CanViewDocumentAsync(tenantId, userId, documentId, ct))
            return AccessDenied<DocumentPermissionsDto>();

        var grants = await _dbContext.FileAccessGrants.AsNoTracking()
            .Where(g => g.TenantId == tenantId && g.StoredFileId == documentId)
            .Select(g => new DocumentPermissionGrantDto(g.Id, g.UserId, g.RoleId, g.Permission))
            .ToListAsync(ct);

        var deptGrants = await _dbContext.DocumentDepartmentGrants.AsNoTracking()
            .Where(g => g.TenantId == tenantId && g.StoredFileId == documentId)
            .Select(g => new DocumentDepartmentGrantDto(g.Id, g.DepartmentId, g.PermissionLevel))
            .ToListAsync(ct);

        return Result.Success(new DocumentPermissionsDto(grants, deptGrants));
    }

    public async Task<Result<Guid>> GrantUserPermissionAsync(
        Guid documentId, GrantDocumentUserPermissionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await CanShareDocumentAsync(tenantId, userId, documentId, ct))
            return ShareAccessDenied<Guid>();

        var grant = FileAccessGrant.Create(tenantId, documentId, request.Permission, userId, _dateTimeProvider.UtcNow, request.UserId);
        await _dbContext.FileAccessGrants.AddAsync(grant, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(grant.Id);
    }

    public async Task<Result<Guid>> GrantRolePermissionAsync(
        Guid documentId, GrantDocumentRolePermissionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await CanShareDocumentAsync(tenantId, userId, documentId, ct))
            return ShareAccessDenied<Guid>();

        var grant = FileAccessGrant.Create(tenantId, documentId, request.Permission, userId, _dateTimeProvider.UtcNow, roleId: request.RoleId);
        await _dbContext.FileAccessGrants.AddAsync(grant, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(grant.Id);
    }

    public async Task<Result> RevokePermissionAsync(Guid grantId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasShareAccessAsync(userId, tenantId, ct))
            return ShareAccessDenied();

        var grant = await _dbContext.FileAccessGrants.FirstOrDefaultAsync(g => g.TenantId == tenantId && g.Id == grantId, ct);
        if (grant is null)
            return Result.Failure(Error.NotFound("Documents.GrantNotFound", "Permission grant was not found."));

        grant.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> GrantDepartmentPermissionAsync(
        Guid documentId, GrantDocumentDepartmentPermissionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        if (!await CanShareDocumentAsync(tenantId, userId, documentId, ct))
            return ShareAccessDenied<Guid>();

        if (await _dbContext.DocumentDepartmentGrants.AnyAsync(g =>
                g.TenantId == tenantId && g.StoredFileId == documentId && g.DepartmentId == request.DepartmentId, ct))
            return Result.Failure<Guid>(Error.Conflict("Documents.DeptGrantExists", "Department grant already exists."));

        var now = _dateTimeProvider.UtcNow;
        var grant = DocumentDepartmentGrant.Create(tenantId, documentId, request.DepartmentId, request.PermissionLevel, userId, now);
        await _dbContext.DocumentDepartmentGrants.AddAsync(grant, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(grant.Id);
    }

    public async Task<Result> RevokeDepartmentGrantAsync(Guid grantId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return TenantFailure();
        if (!await HasShareAccessAsync(userId, tenantId, ct))
            return ShareAccessDenied();

        var grant = await _dbContext.DocumentDepartmentGrants.FirstOrDefaultAsync(g => g.TenantId == tenantId && g.Id == grantId, ct);
        if (grant is null)
            return Result.Failure(Error.NotFound("Documents.GrantNotFound", "Department grant was not found."));

        grant.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<DocumentDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentDashboardDto>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<DocumentDashboardDto>();

        var totalDocuments = await _dbContext.DocumentMetadataEntries.CountAsync(m => m.TenantId == tenantId, ct);
        var totalFolders = await _dbContext.FileFolders.CountAsync(f => f.TenantId == tenantId, ct);
        var checkedOutCount = await _dbContext.DocumentCheckouts.CountAsync(c => c.TenantId == tenantId && c.State == DocumentCheckoutState.CheckedOut, ct);
        var sharedLinksActive = await _dbContext.DocumentShareLinks.CountAsync(s => s.TenantId == tenantId && s.Status == DocumentShareLinkStatus.Active, ct);
        var favoritesCount = await _dbContext.DocumentFavorites.CountAsync(f => f.TenantId == tenantId && f.UserId == userId, ct);
        var recentAccessCount = await _dbContext.DocumentRecentAccesses.CountAsync(r => r.TenantId == tenantId && r.UserId == userId, ct);
        var totalStorageBytes = await _dbContext.StoredFiles
            .Where(f => f.TenantId == tenantId)
            .SumAsync(f => (long?)f.SizeInBytes, ct) ?? 0L;

        var mostDownloaded = await (
            from audit in _dbContext.DocumentAuditEntries.AsNoTracking()
            join file in _dbContext.StoredFiles.AsNoTracking() on audit.StoredFileId equals file.Id
            where audit.TenantId == tenantId && audit.Action == DocumentAuditAction.Download
            group audit by new { audit.StoredFileId, file.FileName } into g
            orderby g.Count() descending
            select new DocumentDownloadStatDto(g.Key.StoredFileId, g.Key.FileName, g.Count()))
            .Take(5)
            .ToListAsync(ct);

        var recentDocs = await (
            from recent in _dbContext.DocumentRecentAccesses.AsNoTracking()
            join file in _dbContext.StoredFiles.AsNoTracking() on recent.StoredFileId equals file.Id
            join meta in _dbContext.DocumentMetadataEntries.AsNoTracking() on file.Id equals meta.StoredFileId
            where recent.TenantId == tenantId && recent.UserId == userId
            orderby recent.AccessedAt descending
            select new DocumentListItemDto(
                file.Id, file.FileName, file.ContentType, file.SizeInBytes, file.CurrentVersion, "1.0",
                file.FolderId, meta.OwnerUserId, meta.CategoryId, meta.TypeId,
                DocumentCheckoutState.Available, true, file.CreatedAt, file.UpdatedAt))
            .Take(5)
            .ToListAsync(ct);

        var recentAudit = await _dbContext.DocumentAuditEntries.AsNoTracking()
            .Where(a => a.TenantId == tenantId)
            .OrderByDescending(a => a.PerformedAt)
            .Take(10)
            .Select(a => new DocumentAuditEntryDto(a.Id, a.StoredFileId, a.Action, a.DetailsJson, a.PerformedByUserId, a.PerformedAt))
            .ToListAsync(ct);

        var versionActivity = await _dbContext.DocumentAuditEntries.AsNoTracking()
            .Where(a => a.TenantId == tenantId && a.Action == DocumentAuditAction.VersionChange)
            .OrderByDescending(a => a.PerformedAt)
            .Take(10)
            .Select(a => new DocumentAuditEntryDto(a.Id, a.StoredFileId, a.Action, a.DetailsJson, a.PerformedByUserId, a.PerformedAt))
            .ToListAsync(ct);

        return Result.Success(new DocumentDashboardDto(
            totalDocuments, totalFolders, checkedOutCount, sharedLinksActive,
            favoritesCount, recentAccessCount, totalStorageBytes,
            recentDocs, mostDownloaded, recentAudit, versionActivity));
    }

    public async Task<Result<PaginatedList<DocumentAuditEntryDto>>> SearchAuditEntriesAsync(
        PaginationRequest pagination, DocumentAuditSearchFilter filter, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<DocumentAuditEntryDto>>();
        if (!await HasReadAccessAsync(userId, tenantId, ct))
            return AccessDenied<PaginatedList<DocumentAuditEntryDto>>();

        var query = _dbContext.DocumentAuditEntries.AsNoTracking().Where(a => a.TenantId == tenantId);
        if (filter.StoredFileId.HasValue)
            query = query.Where(a => a.StoredFileId == filter.StoredFileId);
        if (filter.Action.HasValue)
            query = query.Where(a => a.Action == filter.Action);
        if (filter.PerformedByUserId.HasValue)
            query = query.Where(a => a.PerformedByUserId == filter.PerformedByUserId);
        if (filter.From.HasValue)
            query = query.Where(a => a.PerformedAt >= filter.From);
        if (filter.To.HasValue)
            query = query.Where(a => a.PerformedAt <= filter.To);

        var projected = query.OrderByDescending(a => a.PerformedAt)
            .Select(a => new DocumentAuditEntryDto(a.Id, a.StoredFileId, a.Action, a.DetailsJson, a.PerformedByUserId, a.PerformedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<DocumentPreviewInfoDto>> GetPreviewInfoAsync(
        DocumentPreviewRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
            return AdministrationQueryExtensions.TenantFailure<DocumentPreviewInfoDto>();
        if (!await CanViewDocumentAsync(tenantId, userId, request.DocumentId, ct))
            return AccessDenied<DocumentPreviewInfoDto>();

        var preview = await _previewService.GetPreviewInfoAsync(request, ct);
        return Result.Success(new DocumentPreviewInfoDto(
            request.DocumentId, request.VersionNumber,
            preview.PreviewType, preview.ContentType, preview.IsSupported, preview.Message));
    }

    private async Task<DocumentDetailDto?> LoadDocumentDetailAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct)
    {
        var file = await _dbContext.StoredFiles.Include(f => f.Versions).AsNoTracking()
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == documentId, ct);
        if (file is null) return null;

        var metadata = await _dbContext.DocumentMetadataEntries.AsNoTracking()
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.StoredFileId == documentId, ct);
        if (metadata is null) return null;

        var tags = await (
            from a in _dbContext.DocumentTagAssignments.AsNoTracking()
            join t in _dbContext.DocumentTags.AsNoTracking() on a.TagId equals t.Id
            where a.TenantId == tenantId && a.StoredFileId == documentId
            select new DocumentTagListItemDto(t.Id, t.Name, t.CreatedAt)).ToListAsync(ct);

        var checkout = await _dbContext.DocumentCheckouts.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);

        var currentVersion = file.Versions.OrderByDescending(v => v.VersionNumber).FirstOrDefault();
        var versionLabel = currentVersion?.VersionLabel ?? "1.0";

        return new DocumentDetailDto(
            file.Id, file.FileName, file.ContentType, file.SizeInBytes, file.CurrentVersion, versionLabel,
            file.FolderId, MapMetadata(metadata),
            file.Versions.OrderByDescending(v => v.VersionNumber).Select(MapVersion).ToList(),
            tags, checkout is null ? null : MapCheckout(checkout),
            file.CreatedAt, file.UpdatedAt);
    }

    private async Task RecordRecentAccessAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct)
    {
        var now = _dateTimeProvider.UtcNow;
        var existing = await _dbContext.DocumentRecentAccesses
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.UserId == userId && r.StoredFileId == documentId, ct);
        if (existing is null)
            await _dbContext.DocumentRecentAccesses.AddAsync(DocumentRecentAccess.Create(tenantId, userId, documentId, now, userId), ct);
        else
            existing.Touch(now, userId);
    }

    private async Task LogAuditAsync(
        Guid tenantId, Guid storedFileId, DocumentAuditAction action,
        Guid performedByUserId, DateTimeOffset performedAt, string? detailsJson, CancellationToken ct)
    {
        await _dbContext.DocumentAuditEntries.AddAsync(
            DocumentAuditEntry.Create(tenantId, storedFileId, action, performedByUserId, performedAt, detailsJson), ct);
    }

    private async Task AssignTagsAsync(
        Guid tenantId, Guid storedFileId, IReadOnlyList<string> tagNames, Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        foreach (var tagName in tagNames.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var normalized = tagName.Trim().ToLowerInvariant();
            var tag = await _dbContext.DocumentTags.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.NormalizedName == normalized, ct);
            if (tag is null)
            {
                tag = DocumentTagDefinition.Create(tenantId, tagName, userId, now);
                await _dbContext.DocumentTags.AddAsync(tag, ct);
            }

            if (!await _dbContext.DocumentTagAssignments.AnyAsync(a => a.TenantId == tenantId && a.StoredFileId == storedFileId && a.TagId == tag.Id, ct))
            {
                await _dbContext.DocumentTagAssignments.AddAsync(
                    DocumentTagAssignment.Create(tenantId, storedFileId, tag.Id, userId, now), ct);
            }
        }
    }

    private async Task<DocumentCheckout> GetOrCreateCheckoutAsync(Guid tenantId, Guid documentId, Guid userId, CancellationToken ct)
    {
        var checkout = await _dbContext.DocumentCheckouts
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.StoredFileId == documentId, ct);
        if (checkout is not null) return checkout;

        var now = _dateTimeProvider.UtcNow;
        checkout = DocumentCheckout.Create(tenantId, documentId, userId, now);
        await _dbContext.DocumentCheckouts.AddAsync(checkout, ct);
        return checkout;
    }

    private async Task<bool> CanViewDocumentAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct) =>
        await HasManageAccessAsync(userId, tenantId, ct) ||
        await HasDocumentAccessAsync(tenantId, userId, documentId, DocumentPermissionLevel.View, ct);

    private async Task<bool> CanDownloadDocumentAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct) =>
        await HasManageAccessAsync(userId, tenantId, ct) ||
        await HasDocumentAccessAsync(tenantId, userId, documentId, DocumentPermissionLevel.Download, ct);

    private async Task<bool> CanEditDocumentAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct) =>
        await HasManageAccessAsync(userId, tenantId, ct) ||
        await HasDocumentAccessAsync(tenantId, userId, documentId, DocumentPermissionLevel.Edit, ct);

    private async Task<bool> CanShareDocumentAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct) =>
        await HasShareAccessAsync(userId, tenantId, ct) ||
        await HasDocumentAccessAsync(tenantId, userId, documentId, DocumentPermissionLevel.Share, ct) ||
        await IsDocumentOwnerAsync(tenantId, userId, documentId, ct);

    private async Task<bool> HasDocumentAccessAsync(
        Guid tenantId, Guid userId, Guid documentId, DocumentPermissionLevel requiredLevel, CancellationToken ct)
    {
        if (await IsDocumentOwnerAsync(tenantId, userId, documentId, ct))
            return true;

        var userRoleIds = await GetUserRoleIdsAsync(tenantId, userId, ct);
        var userDeptIds = await GetUserDepartmentIdsAsync(tenantId, userId, ct);

        var hasGrant = await _dbContext.FileAccessGrants.AnyAsync(g =>
            g.TenantId == tenantId && g.StoredFileId == documentId &&
            ((g.UserId == userId) || (g.RoleId != null && userRoleIds.Contains(g.RoleId.Value))), ct);
        if (hasGrant) return MeetsLevel(requiredLevel, DocumentPermissionLevel.View);

        var deptGrant = await _dbContext.DocumentDepartmentGrants
            .Where(g => g.TenantId == tenantId && g.StoredFileId == documentId && userDeptIds.Contains(g.DepartmentId))
            .Select(g => g.PermissionLevel)
            .ToListAsync(ct);
        if (deptGrant.Any(level => MeetsLevel(requiredLevel, level)))
            return true;

        return await _dbContext.DocumentShareLinks.AnyAsync(s =>
            s.TenantId == tenantId && s.StoredFileId == documentId &&
            s.SharedWithUserId == userId && s.Status == DocumentShareLinkStatus.Active, ct);
    }

    private static bool MeetsLevel(DocumentPermissionLevel required, DocumentPermissionLevel granted) =>
        granted switch
        {
            DocumentPermissionLevel.Owner => true,
            DocumentPermissionLevel.Share => required is DocumentPermissionLevel.View or DocumentPermissionLevel.Download or DocumentPermissionLevel.Edit or DocumentPermissionLevel.Share,
            DocumentPermissionLevel.Edit => required is DocumentPermissionLevel.View or DocumentPermissionLevel.Download or DocumentPermissionLevel.Edit,
            DocumentPermissionLevel.Download => required is DocumentPermissionLevel.View or DocumentPermissionLevel.Download,
            _ => required == DocumentPermissionLevel.View
        };

    private async Task<bool> IsDocumentOwnerAsync(Guid tenantId, Guid userId, Guid documentId, CancellationToken ct) =>
        await _dbContext.DocumentMetadataEntries.AnyAsync(m =>
            m.TenantId == tenantId && m.StoredFileId == documentId && m.OwnerUserId == userId, ct);

    private async Task<List<Guid>> GetUserDepartmentIdsAsync(Guid tenantId, Guid userId, CancellationToken ct) =>
        await _dbContext.UserOrganizationAssignments.AsNoTracking()
            .Where(a => a.TenantId == tenantId && a.UserId == userId && a.DepartmentId != null)
            .Select(a => a.DepartmentId!.Value)
            .ToListAsync(ct);

    private async Task<List<Guid>> GetUserRoleIdsAsync(Guid tenantId, Guid userId, CancellationToken ct) =>
        await _dbContext.UserRoleAssignments.AsNoTracking()
            .Where(a => a.TenantId == tenantId && a.UserId == userId)
            .Select(a => a.RoleId)
            .ToListAsync(ct);

    private static DocumentMetadataDto MapMetadata(DocumentMetadata m) => new(
        m.Id, m.OwnerUserId, m.AuthorUserId, m.OwnerDepartmentId, m.OwnerCompanyId,
        m.CategoryId, m.TypeId, m.RelatedModule, m.RelatedEntityType, m.RelatedEntityId,
        m.Keywords, m.CustomMetadataJson, m.Description);

    private static DocumentVersionDto MapVersion(FileVersion v) => new(
        v.VersionNumber, v.MajorVersion, v.MinorVersion, v.IsMajorVersion, v.Comment,
        v.VersionLabel, v.SizeInBytes, v.CreatedAt, v.CreatedByUserId);

    private static DocumentCheckoutDto MapCheckout(DocumentCheckout c) => new(
        c.Id, c.State, c.CheckedOutByUserId, c.CheckedOutAt, c.LockReason);

    private static DocumentShareLinkDto MapShareLink(DocumentShareLink s) => new(
        s.Id, s.StoredFileId, s.Token, s.ExpiresAt, s.MaxDownloads, s.DownloadCount,
        s.Status, s.SharedByUserId, s.SharedWithUserId, s.CreatedAt);

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        userId = _currentUserContext.UserId ?? Guid.Empty;
        return tenantId != Guid.Empty && userId != Guid.Empty;
    }

    private Task<bool> HasReadAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, ReadPermission, ManagePermission);

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, ManagePermission, ct);

    private Task<bool> HasShareAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, SharePermission, ManagePermission);

    private async Task<bool> HasAnyPermissionAsync(Guid userId, Guid tenantId, CancellationToken ct, params string[] permissions)
    {
        foreach (var permission in permissions)
        {
            if (await _permissionService.HasPermissionAsync(userId, tenantId, permission, ct))
                return true;
        }
        return false;
    }

    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));

    private static Result ManageAccessDenied() =>
        Result.Failure(Error.Forbidden("Documents.AccessDenied", "You do not have permission to manage documents."));

    private static Result<T> ManageAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Documents.AccessDenied", "You do not have permission to manage documents."));

    private static Result ShareAccessDenied() =>
        Result.Failure(Error.Forbidden("Documents.ShareDenied", "You do not have permission to share documents."));

    private static Result<T> ShareAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Documents.ShareDenied", "You do not have permission to share documents."));

    private static Result AccessDenied() =>
        Result.Failure(Error.Forbidden("Documents.AccessDenied", "You do not have access to this document."));

    private static Result<T> AccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Documents.AccessDenied", "You do not have access to this document."));
}