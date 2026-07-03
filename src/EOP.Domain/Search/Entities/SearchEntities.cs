using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Search.Entities;

public class SearchIndexEntry : TenantEntity
{
    private SearchIndexEntry() { }

    public SearchEntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Body { get; private set; }
    public string? Snippet { get; private set; }
    public string? Tags { get; private set; }
    public string? Status { get; private set; }
    public string? Priority { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Guid? CompanyId { get; private set; }
    public Guid? BranchId { get; private set; }
    public Guid? OwnerUserId { get; private set; }
    public string? UrlPath { get; private set; }
    public string RequiredPermission { get; private set; } = "search.read";
    public DateTimeOffset? EntityTimestamp { get; private set; }
    public DateTimeOffset IndexedAt { get; private set; }

    public static SearchIndexEntry Create(
        Guid tenantId, SearchEntityType entityType, Guid entityId, string title,
        Guid indexedById, DateTimeOffset indexedAt,
        string? body = null, string? snippet = null, string? tags = null,
        string? status = null, string? priority = null,
        Guid? departmentId = null, Guid? companyId = null, Guid? branchId = null,
        Guid? ownerUserId = null, string? urlPath = null,
        string requiredPermission = "search.read", DateTimeOffset? entityTimestamp = null)
    {
        if (entityId == Guid.Empty)
            throw new DomainException("EntityId is required.");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");

        var e = new SearchIndexEntry
        {
            Id = Guid.NewGuid(),
            EntityType = entityType,
            EntityId = entityId,
            Title = title.Trim(),
            Body = body?.Trim(),
            Snippet = snippet?.Trim(),
            Tags = tags?.Trim(),
            Status = status?.Trim(),
            Priority = priority?.Trim(),
            DepartmentId = departmentId,
            CompanyId = companyId,
            BranchId = branchId,
            OwnerUserId = ownerUserId,
            UrlPath = urlPath?.Trim(),
            RequiredPermission = requiredPermission.Trim().ToLowerInvariant(),
            EntityTimestamp = entityTimestamp,
            IndexedAt = indexedAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(indexedById, indexedAt);
        return e;
    }

    public void UpdateContent(
        string title, string? body, string? snippet, string? tags,
        string? status, string? priority, Guid updatedById, DateTimeOffset updatedAt,
        DateTimeOffset? entityTimestamp = null)
    {
        Title = title.Trim();
        Body = body?.Trim();
        Snippet = snippet?.Trim();
        Tags = tags?.Trim();
        Status = status?.Trim();
        Priority = priority?.Trim();
        EntityTimestamp = entityTimestamp;
        IndexedAt = updatedAt;
        if (IsDeleted) MarkAsRestored(updatedById, updatedAt);
        else MarkAsUpdated(updatedById, updatedAt);
    }

    public void MarkIndexedDeleted(Guid updatedById, DateTimeOffset updatedAt)
    {
        IndexedAt = updatedAt;
        MarkAsDeleted(updatedById, updatedAt);
    }
}

public class SearchHistoryEntry : TenantEntity
{
    private SearchHistoryEntry() { }

    public Guid UserId { get; private set; }
    public string Query { get; private set; } = string.Empty;
    public string? FilterJson { get; private set; }
    public int ResultCount { get; private set; }
    public DateTimeOffset SearchedAt { get; private set; }

    public static SearchHistoryEntry Create(
        Guid tenantId, Guid userId, string query, int resultCount,
        DateTimeOffset searchedAt, string? filterJson = null)
    {
        var e = new SearchHistoryEntry
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Query = query.Trim(),
            FilterJson = filterJson,
            ResultCount = resultCount,
            SearchedAt = searchedAt
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(userId, searchedAt);
        return e;
    }
}

public class SavedSearch : TenantEntity
{
    private SavedSearch() { }

    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Query { get; private set; } = string.Empty;
    public string? FilterJson { get; private set; }
    public bool IsPinned { get; private set; }

    public static SavedSearch Create(
        Guid tenantId, Guid userId, string name, string query,
        DateTimeOffset createdAt, string? filterJson = null, bool isPinned = false)
    {
        var e = new SavedSearch
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Query = query.Trim(),
            FilterJson = filterJson,
            IsPinned = isPinned
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(userId, createdAt);
        return e;
    }

    public void SetPinned(bool isPinned, Guid userId, DateTimeOffset updatedAt)
    {
        IsPinned = isPinned;
        MarkAsUpdated(userId, updatedAt);
    }
}

public class SearchIndexState : TenantEntity
{
    private SearchIndexState() { }

    public SearchEntityType? EntityType { get; private set; }
    public long IndexedCount { get; private set; }
    public DateTimeOffset? LastFullRebuildAt { get; private set; }
    public DateTimeOffset? LastIncrementalAt { get; private set; }
    public SearchIndexHealth Health { get; private set; }
    public string? LastError { get; private set; }
    public long FailedJobCount { get; private set; }

    public static SearchIndexState Create(Guid tenantId, Guid createdById, DateTimeOffset createdAt)
    {
        var e = new SearchIndexState
        {
            Id = Guid.NewGuid(),
            Health = SearchIndexHealth.Healthy,
            IndexedCount = 0
        };
        e.AssignTenant(tenantId);
        e.MarkAsCreated(createdById, createdAt);
        return e;
    }

    public void RecordIncremental(long count, DateTimeOffset at, Guid userId)
    {
        IndexedCount = count;
        LastIncrementalAt = at;
        Health = SearchIndexHealth.Healthy;
        LastError = null;
        MarkAsUpdated(userId, at);
    }

    public void RecordFullRebuild(long count, DateTimeOffset at, Guid userId)
    {
        IndexedCount = count;
        LastFullRebuildAt = at;
        LastIncrementalAt = at;
        Health = SearchIndexHealth.Healthy;
        LastError = null;
        MarkAsUpdated(userId, at);
    }

    public void SetHealth(SearchIndexHealth health, string? error, Guid userId, DateTimeOffset at)
    {
        Health = health;
        LastError = error?.Trim();
        MarkAsUpdated(userId, at);
    }

    public void IncrementFailedJobs(Guid userId, DateTimeOffset at)
    {
        FailedJobCount++;
        MarkAsUpdated(userId, at);
    }
}
