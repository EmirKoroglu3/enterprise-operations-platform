using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Search;

internal sealed class SearchIndexer
{
    private readonly ApplicationDbContext _db;

    public SearchIndexer(ApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<SearchDocument>> BuildTenantDocumentsAsync(Guid tenantId, CancellationToken ct)
    {
        var docs = new List<SearchDocument>();
        docs.AddRange(await IndexMeetingsAsync(tenantId, ct));
        docs.AddRange(await IndexAgendaAsync(tenantId, ct));
        docs.AddRange(await IndexMinutesAsync(tenantId, ct));
        docs.AddRange(await IndexDiscussionsAsync(tenantId, ct));
        docs.AddRange(await IndexDecisionsAsync(tenantId, ct));
        docs.AddRange(await IndexTasksAsync(tenantId, ct));
        docs.AddRange(await IndexWorkflowsAsync(tenantId, ct));
        docs.AddRange(await IndexNotificationsAsync(tenantId, ct));
        docs.AddRange(await IndexDocumentsAsync(tenantId, ct));
        docs.AddRange(await IndexOrganizationAsync(tenantId, ct));
        docs.AddRange(await IndexUsersAsync(tenantId, ct));
        docs.AddRange(await IndexAuditAsync(tenantId, ct));
        docs.AddRange(await IndexMicrosoftAsync(tenantId, ct));
        return docs;
    }

    private async Task<List<SearchDocument>> IndexMeetingsAsync(Guid tenantId, CancellationToken ct) =>
        await _db.Meetings.AsNoTracking()
            .Where(m => m.TenantId == tenantId)
            .Select(m => new SearchDocument(
                tenantId, SearchEntityType.Meeting, m.Id, m.Title, m.Description, null, null,
                m.Status.ToString(), m.Priority.ToString(), m.DepartmentId, m.CompanyId, null,
                m.OrganizerUserId, $"/meetings/{m.Id}", "meetings.read", m.StartAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexAgendaAsync(Guid tenantId, CancellationToken ct) =>
        await _db.AgendaItems.AsNoTracking()
            .Where(a => a.TenantId == tenantId)
            .Select(a => new SearchDocument(
                tenantId, SearchEntityType.AgendaItem, a.Id, a.Title, a.Notes, null, null,
                a.Status.ToString(), null, a.DepartmentId, null, null, a.OwnerUserId,
                $"/meetings/{a.MeetingId}/agenda", "meetings.agenda.read", a.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexMinutesAsync(Guid tenantId, CancellationToken ct) =>
        await _db.MeetingMinutes.AsNoTracking()
            .Where(m => m.TenantId == tenantId)
            .Select(m => new SearchDocument(
                tenantId, SearchEntityType.MeetingMinutes, m.Id,
                $"Meeting minutes v{m.VersionNumber}", null, null, null,
                m.Status.ToString(), null, null, null, null, m.CreatedById,
                $"/meetings/{m.MeetingId}/minutes", "meetings.minutes.read", m.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexDiscussionsAsync(Guid tenantId, CancellationToken ct) =>
        await _db.DiscussionItems.AsNoTracking()
            .Where(d => d.TenantId == tenantId)
            .Select(d => new SearchDocument(
                tenantId, SearchEntityType.Discussion, d.Id, d.Title, d.Summary, null, null,
                d.Status.ToString(), null, null, null, null, d.CreatedById,
                $"/meetings/{d.MeetingId}/discussions", "meetings.read", d.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexDecisionsAsync(Guid tenantId, CancellationToken ct) =>
        await _db.Decisions.AsNoTracking()
            .Where(d => d.TenantId == tenantId)
            .Select(d => new SearchDocument(
                tenantId, SearchEntityType.Decision, d.Id, d.Title, d.Summary, null, null,
                d.Status.ToString(), d.Priority.ToString(), d.ResponsibleDepartmentId, null, null,
                d.OwnerUserId, $"/decisions/{d.Id}", "decisions.read", d.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexTasksAsync(Guid tenantId, CancellationToken ct) =>
        await _db.WorkTasks.AsNoTracking()
            .Where(t => t.TenantId == tenantId)
            .Select(t => new SearchDocument(
                tenantId, SearchEntityType.Task, t.Id, t.Title, t.Description, null, null,
                t.Status.ToString(), t.Priority.ToString(), t.ResponsibleDepartmentId, null, null,
                t.ResponsibleUserId, $"/tasks/{t.Id}", "tasks.read", t.DueDate))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexWorkflowsAsync(Guid tenantId, CancellationToken ct) =>
        await _db.WorkflowDefinitions.AsNoTracking()
            .Where(w => w.TenantId == tenantId)
            .Select(w => new SearchDocument(
                tenantId, SearchEntityType.Workflow, w.Id, w.Name, w.Description, null, null,
                w.IsActive ? "Active" : "Inactive", null, null, null, null, w.CreatedById,
                $"/workflows/{w.Id}", "workflows.read", w.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexNotificationsAsync(Guid tenantId, CancellationToken ct) =>
        await _db.Notifications.AsNoTracking()
            .Where(n => n.TenantId == tenantId)
            .Select(n => new SearchDocument(
                tenantId, SearchEntityType.Notification, n.Id, n.Title, n.Body, n.Summary, null,
                n.Status.ToString(), n.Priority.ToString(), null, null, null, n.CreatedById,
                "/notifications/inbox", "notifications.read", n.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexDocumentsAsync(Guid tenantId, CancellationToken ct) =>
        await (from d in _db.DocumentMetadataEntries.AsNoTracking()
               join f in _db.StoredFiles.AsNoTracking() on d.StoredFileId equals f.Id
               where d.TenantId == tenantId
               select new SearchDocument(
                   tenantId, SearchEntityType.Document, d.Id, f.FileName, d.Description, d.Keywords, null,
                   "Active", null, d.OwnerDepartmentId, d.OwnerCompanyId, null,
                   d.OwnerUserId, $"/documents/{d.Id}", "documents.read", d.CreatedAt))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexOrganizationAsync(Guid tenantId, CancellationToken ct)
    {
        var docs = new List<SearchDocument>();
        docs.AddRange(await _db.Departments.AsNoTracking().Where(d => d.TenantId == tenantId)
            .Select(d => new SearchDocument(tenantId, SearchEntityType.Department, d.Id, d.Name, d.Code, null, null,
                null, null, d.Id, null, d.BranchId, null, null, "organization.structure.read", d.CreatedAt)).ToListAsync(ct));
        docs.AddRange(await _db.Companies.AsNoTracking().Where(c => c.TenantId == tenantId)
            .Select(c => new SearchDocument(tenantId, SearchEntityType.Company, c.Id, c.Name, c.Code, null, null,
                c.Status.ToString(), null, null, c.Id, null, null, null, "organization.structure.read", c.CreatedAt)).ToListAsync(ct));
        docs.AddRange(await _db.Branches.AsNoTracking().Where(b => b.TenantId == tenantId)
            .Select(b => new SearchDocument(tenantId, SearchEntityType.Branch, b.Id, b.Name, b.Code, null, null,
                b.Status.ToString(), null, null, b.CompanyId, b.Id, null, null, "organization.structure.read", b.CreatedAt)).ToListAsync(ct));
        docs.AddRange(await _db.Teams.AsNoTracking().Where(t => t.TenantId == tenantId)
            .Select(t => new SearchDocument(tenantId, SearchEntityType.Team, t.Id, t.Name, t.Code, null, null,
                t.Status.ToString(), null, t.DepartmentId, null, null, null, null, "organization.structure.read", t.CreatedAt)).ToListAsync(ct));
        return docs;
    }

    private async Task<List<SearchDocument>> IndexUsersAsync(Guid tenantId, CancellationToken ct)
    {
        var userIds = await _db.UserTenantMemberships.AsNoTracking()
            .Where(m => m.TenantId == tenantId).Select(m => m.UserId).ToListAsync(ct);
        return await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new SearchDocument(
                tenantId, SearchEntityType.User, u.Id,
                u.Email ?? u.UserName ?? u.Id.ToString(), u.UserName, null, null,
                null, null, null, null, null, u.Id, null, "identity.users.read", null))
            .ToListAsync(ct);
    }

    private async Task<List<SearchDocument>> IndexAuditAsync(Guid tenantId, CancellationToken ct) =>
        await _db.AuditLogs.AsNoTracking()
            .Where(a => a.TenantId == tenantId)
            .OrderByDescending(a => a.Timestamp)
            .Take(5000)
            .Select(a => new SearchDocument(
                tenantId, SearchEntityType.AuditLog, a.Id,
                $"{a.Action} {a.EntityType}", a.NewValues, null, null,
                a.Action.ToString(), null, null, null, null, a.UserId,
                null, "audit.logs.read", a.Timestamp))
            .ToListAsync(ct);

    private async Task<List<SearchDocument>> IndexMicrosoftAsync(Guid tenantId, CancellationToken ct) =>
        await _db.MicrosoftSyncJobs.AsNoTracking()
            .Where(j => j.TenantId == tenantId)
            .Select(j => new SearchDocument(
                tenantId, SearchEntityType.Microsoft365, j.Id,
                $"{j.Provider} sync", j.ErrorMessage, null, null,
                j.Status.ToString(), null, null, null, null, j.CreatedById,
                "/microsoft/dashboard", "microsoft.read", j.StartedAt))
            .ToListAsync(ct);
}
