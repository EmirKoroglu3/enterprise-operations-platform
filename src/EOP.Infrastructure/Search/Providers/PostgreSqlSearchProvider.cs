using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Entities;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Search.Providers;

internal sealed class PostgreSqlSearchProvider : ISearchProvider
{
    private readonly ApplicationDbContext _db;

    public PostgreSqlSearchProvider(ApplicationDbContext db) => _db = db;

    public SearchProviderKind Kind => SearchProviderKind.PostgreSql;
    public string ProviderName => "PostgreSQL Full Text Search";
    public bool IsFunctional => true;

    public async Task<SearchProviderResult> SearchAsync(SearchProviderQuery query, CancellationToken cancellationToken = default)
    {
        var keywords = query.Keywords.Trim();
        var baseQuery = _db.Set<SearchIndexEntry>()
            .AsNoTracking()
            .Where(e => e.TenantId == query.TenantId && !e.IsDeleted);

        baseQuery = ApplyFilters(baseQuery, query);

        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var pattern = $"%{keywords}%";
            baseQuery = baseQuery.Where(e =>
                EF.Functions.ILike(e.Title, pattern) ||
                (e.Body != null && EF.Functions.ILike(e.Body, pattern)) ||
                (e.Tags != null && EF.Functions.ILike(e.Tags, pattern)));
        }

        if (query.UserPermissions.Count > 0)
        {
            var perms = query.UserPermissions.ToList();
            baseQuery = baseQuery.Where(e => perms.Contains(e.RequiredPermission));
        }

        var total = await baseQuery.CountAsync(cancellationToken);

        var ordered = query.SortBy switch
        {
            SearchSortBy.DateAsc => baseQuery.OrderBy(e => e.EntityTimestamp),
            SearchSortBy.DateDesc => baseQuery.OrderByDescending(e => e.EntityTimestamp),
            SearchSortBy.Title => baseQuery.OrderBy(e => e.Title),
            _ => baseQuery.OrderByDescending(e => e.IndexedAt)
        };

        var items = await ordered
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var groups = await baseQuery
            .GroupBy(e => e.EntityType)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var hits = items.Select(e => new SearchProviderHit(
            e.Id, e.EntityType, e.EntityId, e.Title,
            e.Snippet ?? Truncate(e.Body, 200),
            Highlight(e.Title, e.Body, keywords),
            e.UrlPath, e.Status, e.Priority, e.Tags, e.EntityTimestamp,
            RankScore(e, keywords))).ToList();

        var groupDict = groups.ToDictionary(g => g.Key, g => g.Count);
        return new SearchProviderResult(hits, total, groupDict);
    }

    public async Task UpsertDocumentsAsync(IReadOnlyList<SearchDocument> documents, CancellationToken cancellationToken = default)
    {
        foreach (var doc in documents)
        {
            var existing = await _db.Set<SearchIndexEntry>()
                .FirstOrDefaultAsync(e => e.TenantId == doc.TenantId && e.EntityType == doc.EntityType && e.EntityId == doc.EntityId, cancellationToken);

            if (existing is null)
            {
                var entry = SearchIndexEntry.Create(
                    doc.TenantId, doc.EntityType, doc.EntityId, doc.Title,
                    Guid.Empty, DateTimeOffset.UtcNow,
                    doc.Body, doc.Snippet, doc.Tags, doc.Status, doc.Priority,
                    doc.DepartmentId, doc.CompanyId, doc.BranchId, doc.OwnerUserId,
                    doc.UrlPath, doc.RequiredPermission, doc.EntityTimestamp);
                await _db.Set<SearchIndexEntry>().AddAsync(entry, cancellationToken);
            }
            else
            {
                existing.UpdateContent(doc.Title, doc.Body, doc.Snippet, doc.Tags, doc.Status, doc.Priority,
                    Guid.Empty, DateTimeOffset.UtcNow, doc.EntityTimestamp);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteDocumentAsync(Guid tenantId, SearchEntityType entityType, Guid entityId, CancellationToken cancellationToken = default)
    {
        var entry = await _db.Set<SearchIndexEntry>()
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.EntityType == entityType && e.EntityId == entityId, cancellationToken);
        if (entry is not null)
        {
                entry.MarkIndexedDeleted(Guid.Empty, DateTimeOffset.UtcNow);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    public Task<long> RebuildTenantIndexAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
        _db.Set<SearchIndexEntry>().LongCountAsync(e => e.TenantId == tenantId && !e.IsDeleted, cancellationToken);

    public async Task RepairIndexAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        await _db.Set<SearchIndexEntry>()
            .Where(e => e.TenantId == tenantId && e.IsDeleted)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public Task CleanupDeletedAsync(Guid tenantId, CancellationToken cancellationToken = default) =>
        RepairIndexAsync(tenantId, cancellationToken);

    private static IQueryable<SearchIndexEntry> ApplyFilters(IQueryable<SearchIndexEntry> query, SearchProviderQuery q)
    {
        if (q.EntityTypes is { Count: > 0 })
            query = query.Where(e => q.EntityTypes.Contains(e.EntityType));
        if (q.From.HasValue)
            query = query.Where(e => e.EntityTimestamp >= q.From.Value);
        if (q.To.HasValue)
            query = query.Where(e => e.EntityTimestamp <= q.To.Value);
        if (q.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == q.DepartmentId);
        if (q.CompanyId.HasValue)
            query = query.Where(e => e.CompanyId == q.CompanyId);
        if (q.BranchId.HasValue)
            query = query.Where(e => e.BranchId == q.BranchId);
        if (q.OwnerUserId.HasValue)
            query = query.Where(e => e.OwnerUserId == q.OwnerUserId);
        if (!string.IsNullOrWhiteSpace(q.Status))
            query = query.Where(e => e.Status == q.Status);
        if (!string.IsNullOrWhiteSpace(q.Priority))
            query = query.Where(e => e.Priority == q.Priority);
        if (!string.IsNullOrWhiteSpace(q.Tags))
            query = query.Where(e => e.Tags != null && EF.Functions.ILike(e.Tags, $"%{q.Tags}%"));
        return query;
    }

    private static string? Truncate(string? value, int max) =>
        value is null ? null : value.Length <= max ? value : value[..max] + "...";

    private static string? Highlight(string title, string? body, string keywords)
    {
        if (string.IsNullOrWhiteSpace(keywords)) return null;
        var text = body ?? title;
        var idx = text.IndexOf(keywords, StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return Truncate(text, 160);
        var start = Math.Max(0, idx - 40);
        return "..." + text[start..Math.Min(text.Length, start + 160)] + "...";
    }

    private static double RankScore(SearchIndexEntry e, string keywords)
    {
        if (string.IsNullOrWhiteSpace(keywords)) return 1;
        var score = 0.0;
        if (e.Title.Contains(keywords, StringComparison.OrdinalIgnoreCase)) score += 10;
        if (e.Body?.Contains(keywords, StringComparison.OrdinalIgnoreCase) == true) score += 5;
        if (e.Tags?.Contains(keywords, StringComparison.OrdinalIgnoreCase) == true) score += 3;
        return score;
    }
}
