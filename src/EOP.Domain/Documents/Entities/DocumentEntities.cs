using EOP.Domain.Documents.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Documents.Entities;

public class DocumentCategoryDefinition : TenantEntity
{
    private DocumentCategoryDefinition() { }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public static DocumentCategoryDefinition Create(
        Guid tenantId, string code, string name, Guid createdById, DateTimeOffset createdAt, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category code and name are required.");

        var e = new DocumentCategoryDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim(),
            IsActive = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(string name, string? description, bool isActive, Guid updatedById, DateTimeOffset updatedAt)
    {
        Name = name.Trim();
        Description = description?.Trim();
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class DocumentTypeDefinition : TenantEntity
{
    private DocumentTypeDefinition() { }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? AllowedExtensions { get; private set; }
    public bool IsActive { get; private set; }

    public static DocumentTypeDefinition Create(
        Guid tenantId, string code, string name, Guid createdById, DateTimeOffset createdAt,
        string? description = null, string? allowedExtensions = null)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new DomainException("Type code and name are required.");

        var e = new DocumentTypeDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim(),
            AllowedExtensions = allowedExtensions?.Trim(),
            IsActive = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(string name, string? description, string? allowedExtensions, bool isActive, Guid updatedById, DateTimeOffset updatedAt)
    {
        Name = name.Trim();
        Description = description?.Trim();
        AllowedExtensions = allowedExtensions?.Trim();
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class DocumentTemplateDefinition : TenantEntity
{
    private DocumentTemplateDefinition() { }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? DocumentTypeId { get; private set; }
    public Guid? StoredFileId { get; private set; }
    public bool IsActive { get; private set; }

    public static DocumentTemplateDefinition Create(
        Guid tenantId, string code, string name, Guid createdById, DateTimeOffset createdAt,
        string? description = null, Guid? documentTypeId = null, Guid? storedFileId = null)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new DomainException("Template code and name are required.");

        var e = new DocumentTemplateDefinition
        {
            Id = Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description?.Trim(),
            DocumentTypeId = documentTypeId,
            StoredFileId = storedFileId,
            IsActive = true
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(string name, string? description, Guid? documentTypeId, Guid? storedFileId, bool isActive, Guid updatedById, DateTimeOffset updatedAt)
    {
        Name = name.Trim();
        Description = description?.Trim();
        DocumentTypeId = documentTypeId;
        StoredFileId = storedFileId;
        IsActive = isActive;
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class DocumentTagDefinition : TenantEntity
{
    private DocumentTagDefinition() { }

    public string Name { get; private set; } = string.Empty;
    public string NormalizedName { get; private set; } = string.Empty;

    public static DocumentTagDefinition Create(Guid tenantId, string name, Guid createdById, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tag name is required.");

        var normalized = name.Trim().ToLowerInvariant();
        var e = new DocumentTagDefinition
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            NormalizedName = normalized
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }
}

public class DocumentTagAssignment : TenantEntity
{
    private DocumentTagAssignment() { }

    public Guid StoredFileId { get; private set; }
    public Guid TagId { get; private set; }

    public static DocumentTagAssignment Create(Guid tenantId, Guid storedFileId, Guid tagId, Guid createdById, DateTimeOffset createdAt)
    {
        var e = new DocumentTagAssignment
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            TagId = tagId
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }
}

public class DocumentMetadata : TenantEntity
{
    private DocumentMetadata() { }

    public Guid StoredFileId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public Guid? AuthorUserId { get; private set; }
    public Guid? OwnerDepartmentId { get; private set; }
    public Guid? OwnerCompanyId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Guid? TypeId { get; private set; }
    public DocumentRelatedModule RelatedModule { get; private set; }
    public string? RelatedEntityType { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public string? Keywords { get; private set; }
    public string? CustomMetadataJson { get; private set; }
    public string? Description { get; private set; }

    public static DocumentMetadata Create(
        Guid tenantId, Guid storedFileId, Guid ownerUserId, Guid createdById, DateTimeOffset createdAt,
        Guid? authorUserId = null, Guid? ownerDepartmentId = null, Guid? ownerCompanyId = null,
        Guid? categoryId = null, Guid? typeId = null,
        DocumentRelatedModule relatedModule = DocumentRelatedModule.System,
        string? relatedEntityType = null, Guid? relatedEntityId = null,
        string? keywords = null, string? customMetadataJson = null, string? description = null)
    {
        var e = new DocumentMetadata
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            OwnerUserId = ownerUserId,
            AuthorUserId = authorUserId ?? ownerUserId,
            OwnerDepartmentId = ownerDepartmentId,
            OwnerCompanyId = ownerCompanyId,
            CategoryId = categoryId,
            TypeId = typeId,
            RelatedModule = relatedModule,
            RelatedEntityType = relatedEntityType?.Trim(),
            RelatedEntityId = relatedEntityId,
            Keywords = keywords?.Trim(),
            CustomMetadataJson = customMetadataJson,
            Description = description?.Trim()
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void Update(
        Guid? authorUserId, Guid? ownerDepartmentId, Guid? ownerCompanyId,
        Guid? categoryId, Guid? typeId, DocumentRelatedModule relatedModule,
        string? relatedEntityType, Guid? relatedEntityId,
        string? keywords, string? customMetadataJson, string? description,
        Guid updatedById, DateTimeOffset updatedAt)
    {
        AuthorUserId = authorUserId;
        OwnerDepartmentId = ownerDepartmentId;
        OwnerCompanyId = ownerCompanyId;
        CategoryId = categoryId;
        TypeId = typeId;
        RelatedModule = relatedModule;
        RelatedEntityType = relatedEntityType?.Trim();
        RelatedEntityId = relatedEntityId;
        Keywords = keywords?.Trim();
        CustomMetadataJson = customMetadataJson;
        Description = description?.Trim();
        MarkAsUpdated(updatedById, updatedAt);
    }
}

public class DocumentFavorite : TenantEntity
{
    private DocumentFavorite() { }

    public Guid UserId { get; private set; }
    public Guid StoredFileId { get; private set; }

    public static DocumentFavorite Create(Guid tenantId, Guid userId, Guid storedFileId, Guid createdById, DateTimeOffset createdAt)
    {
        var e = new DocumentFavorite { Id = Guid.NewGuid(), UserId = userId, StoredFileId = storedFileId };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }
}

public class DocumentRecentAccess : TenantEntity
{
    private DocumentRecentAccess() { }

    public Guid UserId { get; private set; }
    public Guid StoredFileId { get; private set; }
    public DateTimeOffset AccessedAt { get; private set; }

    public static DocumentRecentAccess Create(Guid tenantId, Guid userId, Guid storedFileId, DateTimeOffset accessedAt, Guid createdById)
    {
        var e = new DocumentRecentAccess
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StoredFileId = storedFileId,
            AccessedAt = accessedAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, accessedAt);
        return e;
    }

    public void Touch(DateTimeOffset accessedAt, Guid updatedById)
    {
        AccessedAt = accessedAt;
        MarkAsUpdated(updatedById, accessedAt);
    }
}

public class DocumentShareLink : TenantEntity
{
    private DocumentShareLink() { }

    public Guid StoredFileId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTimeOffset? ExpiresAt { get; private set; }
    public int? MaxDownloads { get; private set; }
    public int DownloadCount { get; private set; }
    public DocumentShareLinkStatus Status { get; private set; } = DocumentShareLinkStatus.Active;
    public Guid SharedByUserId { get; private set; }
    public Guid? SharedWithUserId { get; private set; }

    public static DocumentShareLink CreateInternal(
        Guid tenantId, Guid storedFileId, Guid sharedByUserId, Guid sharedWithUserId,
        Guid createdById, DateTimeOffset createdAt, DateTimeOffset? expiresAt = null, int? maxDownloads = null)
    {
        var e = new DocumentShareLink
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            Token = Guid.NewGuid().ToString("N"),
            SharedByUserId = sharedByUserId,
            SharedWithUserId = sharedWithUserId,
            ExpiresAt = expiresAt,
            MaxDownloads = maxDownloads,
            DownloadCount = 0,
            Status = DocumentShareLinkStatus.Active
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public static DocumentShareLink CreateTemporary(
        Guid tenantId, Guid storedFileId, Guid sharedByUserId,
        Guid createdById, DateTimeOffset createdAt, DateTimeOffset expiresAt, int? maxDownloads = null)
    {
        var e = new DocumentShareLink
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
            SharedByUserId = sharedByUserId,
            ExpiresAt = expiresAt,
            MaxDownloads = maxDownloads,
            DownloadCount = 0,
            Status = DocumentShareLinkStatus.Active
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void RecordDownload(DateTimeOffset downloadedAt, Guid updatedById)
    {
        DownloadCount++;
        if (MaxDownloads.HasValue && DownloadCount >= MaxDownloads.Value)
            Status = DocumentShareLinkStatus.Exhausted;
        if (ExpiresAt.HasValue && downloadedAt > ExpiresAt.Value)
            Status = DocumentShareLinkStatus.Expired;
        MarkAsUpdated(updatedById, downloadedAt);
    }

    public void Revoke(Guid updatedById, DateTimeOffset revokedAt)
    {
        Status = DocumentShareLinkStatus.Revoked;
        MarkAsUpdated(updatedById, revokedAt);
    }

    public bool IsValid(DateTimeOffset now) =>
        Status == DocumentShareLinkStatus.Active &&
        (!ExpiresAt.HasValue || now <= ExpiresAt.Value) &&
        (!MaxDownloads.HasValue || DownloadCount < MaxDownloads.Value);
}

public class DocumentCheckout : TenantEntity
{
    private DocumentCheckout() { }

    public Guid StoredFileId { get; private set; }
    public DocumentCheckoutState State { get; private set; } = DocumentCheckoutState.Available;
    public Guid? CheckedOutByUserId { get; private set; }
    public DateTimeOffset? CheckedOutAt { get; private set; }
    public string? LockReason { get; private set; }

    public static DocumentCheckout Create(Guid tenantId, Guid storedFileId, Guid createdById, DateTimeOffset createdAt)
    {
        var e = new DocumentCheckout
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            State = DocumentCheckoutState.Available
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void CheckOut(Guid userId, DateTimeOffset checkedOutAt, Guid updatedById)
    {
        if (State != DocumentCheckoutState.Available)
            throw new DomainException("Document is not available for checkout.");
        State = DocumentCheckoutState.CheckedOut;
        CheckedOutByUserId = userId;
        CheckedOutAt = checkedOutAt;
        MarkAsUpdated(updatedById, checkedOutAt);
    }

    public void CheckIn(Guid userId, DateTimeOffset checkedInAt, Guid updatedById)
    {
        if (State != DocumentCheckoutState.CheckedOut || CheckedOutByUserId != userId)
            throw new DomainException("Document is not checked out by this user.");
        State = DocumentCheckoutState.Available;
        CheckedOutByUserId = null;
        CheckedOutAt = null;
        MarkAsUpdated(updatedById, checkedInAt);
    }

    public void Lock(string? reason, Guid updatedById, DateTimeOffset lockedAt)
    {
        State = DocumentCheckoutState.Locked;
        LockReason = reason?.Trim();
        MarkAsUpdated(updatedById, lockedAt);
    }

    public void Unlock(Guid updatedById, DateTimeOffset unlockedAt)
    {
        State = DocumentCheckoutState.Available;
        LockReason = null;
        CheckedOutByUserId = null;
        CheckedOutAt = null;
        MarkAsUpdated(updatedById, unlockedAt);
    }
}

public class DocumentDepartmentGrant : TenantEntity
{
    private DocumentDepartmentGrant() { }

    public Guid StoredFileId { get; private set; }
    public Guid DepartmentId { get; private set; }
    public DocumentPermissionLevel PermissionLevel { get; private set; }

    public static DocumentDepartmentGrant Create(
        Guid tenantId, Guid storedFileId, Guid departmentId, DocumentPermissionLevel permissionLevel,
        Guid createdById, DateTimeOffset createdAt)
    {
        var e = new DocumentDepartmentGrant
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            DepartmentId = departmentId,
            PermissionLevel = permissionLevel
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }
}

public class DocumentAuditEntry : TenantEntity
{
    private DocumentAuditEntry() { }

    public Guid StoredFileId { get; private set; }
    public DocumentAuditAction Action { get; private set; }
    public string? DetailsJson { get; private set; }
    public Guid PerformedByUserId { get; private set; }
    public DateTimeOffset PerformedAt { get; private set; }

    public static DocumentAuditEntry Create(
        Guid tenantId, Guid storedFileId, DocumentAuditAction action,
        Guid performedByUserId, DateTimeOffset performedAt, string? detailsJson = null)
    {
        var e = new DocumentAuditEntry
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            Action = action,
            DetailsJson = detailsJson,
            PerformedByUserId = performedByUserId,
            PerformedAt = performedAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(performedByUserId, performedAt);
        return e;
    }
}
