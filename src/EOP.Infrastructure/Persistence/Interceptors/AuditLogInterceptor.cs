using System.Text.Json;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Correlation;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Decisions.Entities;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Notifications.Entities;
using EOP.Domain.Documents.Entities;
using EOP.Domain.Identity.Enums;
using EOP.Infrastructure.Identity.Entities;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EOP.Infrastructure.Persistence.Interceptors;

public sealed class AuditLogInterceptor : SaveChangesInterceptor
{
    private static readonly HashSet<string> AuditedEntityTypes =
    [
        nameof(ApplicationUser),
        nameof(Role),
        nameof(Permission),
        nameof(UserTenantMembership),
        nameof(UserRoleAssignment),
        nameof(Meeting),
        nameof(MeetingParticipant),
        nameof(MeetingAttendanceRecord),
        nameof(MeetingDocument),
        nameof(MeetingType),
        nameof(MeetingCategory),
        nameof(MeetingLabel),
        nameof(MeetingTemplate),
        nameof(MeetingRoom),
        nameof(AgendaItem),
        nameof(AgendaItemAttachment),
        nameof(AgendaCategory),
        nameof(AgendaTag),
        nameof(AgendaTemplate),
        nameof(MeetingLiveSession),
        nameof(MeetingMinutes),
        nameof(MinutesSection),
        nameof(MinutesVersion),
        nameof(DiscussionItem),
        nameof(PendingDecision),
        nameof(PendingActionItem),
        nameof(MeetingTimelineEvent),
        nameof(Decision),
        nameof(DecisionType),
        nameof(DecisionCategory),
        nameof(DecisionStateTransition),
        nameof(DecisionApprovalStep),
        nameof(DecisionApprovalRecord),
        nameof(DecisionAuditEvent),
        nameof(WorkTask),
        nameof(WorkTaskType),
        nameof(WorkTaskCategory),
        nameof(WorkTaskTag),
        nameof(WorkTaskTemplate),
        nameof(WorkTaskSlaPolicy),
        nameof(WorkTaskKanbanColumn),
        nameof(WorkTaskComment),
        nameof(WorkTaskActivityEvent),
        nameof(WorkflowCategory),
        nameof(WorkflowTemplate),
        nameof(WorkflowDefinition),
        nameof(WorkflowVersion),
        nameof(WorkflowNode),
        nameof(WorkflowEdge),
        nameof(WorkflowInstance),
        nameof(WorkflowLinkedObject),
        nameof(WorkflowStepExecution),
        nameof(WorkflowExecutionEvent),
        nameof(WorkflowApprovalRequest),
        nameof(WorkflowApprovalAssignee),
        nameof(WorkflowApprovalRecord),
        nameof(BackgroundJobDefinition),
        nameof(BackgroundJobSchedule),
        nameof(BackgroundJobRetryPolicy),
        nameof(BackgroundJobExecution),
        nameof(BackgroundJobExecutionAttempt),
        nameof(BackgroundJobDeadLetterItem),
        nameof(NotificationTypeDefinition),
        nameof(NotificationCategoryDefinition),
        nameof(NotificationMessage),
        nameof(NotificationInboxItem),
        nameof(NotificationDelivery),
        nameof(NotificationUserPreference),
        nameof(DocumentCategoryDefinition),
        nameof(DocumentTypeDefinition),
        nameof(DocumentTemplateDefinition),
        nameof(DocumentTagDefinition),
        nameof(DocumentTagAssignment),
        nameof(DocumentMetadata),
        nameof(DocumentFavorite),
        nameof(DocumentRecentAccess),
        nameof(DocumentShareLink),
        nameof(DocumentCheckout),
        nameof(DocumentDepartmentGrant),
        nameof(DocumentAuditEntry)
    ];

    private readonly ICurrentUserContext _currentUserContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogInterceptor(
        ICurrentUserContext currentUserContext,
        ITenantContext tenantContext,
        ICorrelationIdProvider correlationIdProvider,
        IDateTimeProvider dateTimeProvider,
        IHttpContextAccessor httpContextAccessor)
    {
        _currentUserContext = currentUserContext;
        _tenantContext = tenantContext;
        _correlationIdProvider = correlationIdProvider;
        _dateTimeProvider = dateTimeProvider;
        _httpContextAccessor = httpContextAccessor;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is ApplicationDbContext dbContext)
        {
            AppendAuditLogs(dbContext);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AppendAuditLogs(ApplicationDbContext dbContext)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
        var userAgent = httpContext?.Request.Headers.UserAgent.ToString();
        var correlationId = _correlationIdProvider.CorrelationId == Guid.Empty
            ? (Guid?)null
            : _correlationIdProvider.CorrelationId;
        var userId = _currentUserContext.UserId;
        var tenantId = _tenantContext.TenantId;
        var timestamp = _dateTimeProvider.UtcNow;

        var entries = dbContext.ChangeTracker.Entries()
            .Where(entry => entry.Entity is not AuditLog && entry.State is not (EntityState.Detached or EntityState.Unchanged))
            .ToList();

        foreach (var entry in entries)
        {
            var entityTypeName = entry.Entity.GetType().Name;

            if (!AuditedEntityTypes.Contains(entityTypeName))
            {
                continue;
            }

            var action = entry.State switch
            {
                EntityState.Added => AuditAction.Created,
                EntityState.Modified => AuditAction.Updated,
                EntityState.Deleted => AuditAction.Deleted,
                _ => (AuditAction?)null
            };

            if (action is null)
            {
                continue;
            }

            var entityId = entry.Entity is BaseEntity baseEntity ? baseEntity.Id : (Guid?)null;
            var oldValues = entry.State is EntityState.Modified or EntityState.Deleted
                ? SerializeValues(entry.OriginalValues)
                : null;
            var newValues = entry.State is EntityState.Added or EntityState.Modified
                ? SerializeValues(entry.CurrentValues)
                : null;

            dbContext.AuditLogs.Add(
                AuditLog.Create(
                    action.Value,
                    entityTypeName,
                    entityId,
                    tenantId,
                    userId,
                    oldValues,
                    newValues,
                    ipAddress,
                    userAgent,
                    correlationId,
                    timestamp));
        }
    }

    private static string? SerializeValues(PropertyValues values)
    {
        var dictionary = values.Properties
            .Where(property => !property.IsShadowProperty())
            .ToDictionary(
                property => property.Name,
                property => values[property.Name]);

        return dictionary.Count == 0 ? null : JsonSerializer.Serialize(dictionary);
    }
}
