using EOP.BuildingBlocks.Messaging;
using EOP.Domain.Administration.Entities;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.Decisions.Entities;
using EOP.Domain.Identity.Entities;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Organization.Entities;
using EOP.Domain.Platform.Entities;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Notifications.Entities;
using EOP.Domain.Documents.Entities;
using EOP.Domain.Microsoft.Entities;
using EOP.Domain.Analytics.Entities;
using EOP.Domain.Search.Entities;
using EOP.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDomainEventDispatcher domainEventDispatcher)
        : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<TenantConfigurationEntry> TenantConfigurationEntries => Set<TenantConfigurationEntry>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Team> Teams => Set<Team>();

    public DbSet<Position> Positions => Set<Position>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<Role> AuthorizationRoles => Set<Role>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<UserTenantMembership> UserTenantMemberships => Set<UserTenantMembership>();

    public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<BusinessUnit> BusinessUnits => Set<BusinessUnit>();

    public DbSet<UserLoginHistory> UserLoginHistories => Set<UserLoginHistory>();

    public DbSet<UserSession> UserSessions => Set<UserSession>();

    public DbSet<UserOrganizationAssignment> UserOrganizationAssignments => Set<UserOrganizationAssignment>();

    public DbSet<TenantSetting> TenantSettings => Set<TenantSetting>();

    public DbSet<BusinessCalendar> BusinessCalendars => Set<BusinessCalendar>();

    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();

    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();

    public DbSet<FileFolder> FileFolders => Set<FileFolder>();

    public DbSet<FileAccessGrant> FileAccessGrants => Set<FileAccessGrant>();

    public DbSet<UserDashboard> UserDashboards => Set<UserDashboard>();

    public DbSet<PermissionGroup> PermissionGroups => Set<PermissionGroup>();

    public DbSet<Meeting> Meetings => Set<Meeting>();

    public DbSet<MeetingParticipant> MeetingParticipants => Set<MeetingParticipant>();

    public DbSet<MeetingAttendanceRecord> MeetingAttendanceRecords => Set<MeetingAttendanceRecord>();

    public DbSet<MeetingDocument> MeetingDocuments => Set<MeetingDocument>();

    public DbSet<MeetingLabelAssignment> MeetingLabelAssignments => Set<MeetingLabelAssignment>();

    public DbSet<MeetingType> MeetingTypes => Set<MeetingType>();

    public DbSet<MeetingCategory> MeetingCategories => Set<MeetingCategory>();

    public DbSet<MeetingLabel> MeetingLabels => Set<MeetingLabel>();

    public DbSet<MeetingTemplate> MeetingTemplates => Set<MeetingTemplate>();

    public DbSet<MeetingRoom> MeetingRooms => Set<MeetingRoom>();

    public DbSet<AgendaItem> AgendaItems => Set<AgendaItem>();

    public DbSet<AgendaItemTagAssignment> AgendaItemTagAssignments => Set<AgendaItemTagAssignment>();

    public DbSet<AgendaItemPrivateViewer> AgendaItemPrivateViewers => Set<AgendaItemPrivateViewer>();

    public DbSet<AgendaItemAttachment> AgendaItemAttachments => Set<AgendaItemAttachment>();

    public DbSet<AgendaCategory> AgendaCategories => Set<AgendaCategory>();

    public DbSet<AgendaTag> AgendaTags => Set<AgendaTag>();

    public DbSet<AgendaTemplate> AgendaTemplates => Set<AgendaTemplate>();

    public DbSet<AgendaTemplateItem> AgendaTemplateItems => Set<AgendaTemplateItem>();

    public DbSet<MeetingLiveSession> MeetingLiveSessions => Set<MeetingLiveSession>();

    public DbSet<MeetingMinutes> MeetingMinutes => Set<MeetingMinutes>();

    public DbSet<MinutesSection> MinutesSections => Set<MinutesSection>();

    public DbSet<MinutesVersion> MinutesVersions => Set<MinutesVersion>();

    public DbSet<MinutesSpeakerEntry> MinutesSpeakerEntries => Set<MinutesSpeakerEntry>();

    public DbSet<MinutesSectionComment> MinutesSectionComments => Set<MinutesSectionComment>();

    public DbSet<MinutesSectionAttachment> MinutesSectionAttachments => Set<MinutesSectionAttachment>();

    public DbSet<DiscussionItem> DiscussionItems => Set<DiscussionItem>();

    public DbSet<DiscussionParticipant> DiscussionParticipants => Set<DiscussionParticipant>();

    public DbSet<PendingDecision> PendingDecisions => Set<PendingDecision>();

    public DbSet<PendingActionItem> PendingActionItems => Set<PendingActionItem>();

    public DbSet<MeetingTimelineEvent> MeetingTimelineEvents => Set<MeetingTimelineEvent>();

    // Decisions
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<DecisionType> DecisionTypes => Set<DecisionType>();
    public DbSet<DecisionCategory> DecisionCategories => Set<DecisionCategory>();
    public DbSet<DecisionStakeholder> DecisionStakeholders => Set<DecisionStakeholder>();
    public DbSet<DecisionReviewCommitteeMember> DecisionReviewCommitteeMembers => Set<DecisionReviewCommitteeMember>();
    public DbSet<DecisionLinkedObject> DecisionLinkedObjects => Set<DecisionLinkedObject>();
    public DbSet<DecisionDocumentLink> DecisionDocumentLinks => Set<DecisionDocumentLink>();
    public DbSet<DecisionStateTransition> DecisionStateTransitions => Set<DecisionStateTransition>();
    public DbSet<DecisionApprovalStep> DecisionApprovalSteps => Set<DecisionApprovalStep>();
    public DbSet<DecisionApprovalRecord> DecisionApprovalRecords => Set<DecisionApprovalRecord>();
    public DbSet<DecisionAuditEvent> DecisionAuditEvents => Set<DecisionAuditEvent>();

    // Tasks
    public DbSet<WorkTask> WorkTasks => Set<WorkTask>();
    public DbSet<WorkTaskType> WorkTaskTypes => Set<WorkTaskType>();
    public DbSet<WorkTaskCategory> WorkTaskCategories => Set<WorkTaskCategory>();
    public DbSet<WorkTaskTag> WorkTaskTags => Set<WorkTaskTag>();
    public DbSet<WorkTaskTemplate> WorkTaskTemplates => Set<WorkTaskTemplate>();
    public DbSet<WorkTaskSlaPolicy> WorkTaskSlaPolicies => Set<WorkTaskSlaPolicy>();
    public DbSet<WorkTaskKanbanColumn> WorkTaskKanbanColumns => Set<WorkTaskKanbanColumn>();
    public DbSet<WorkTaskAssignee> WorkTaskAssignees => Set<WorkTaskAssignee>();
    public DbSet<WorkTaskTagAssignment> WorkTaskTagAssignments => Set<WorkTaskTagAssignment>();
    public DbSet<WorkTaskChecklistItem> WorkTaskChecklistItems => Set<WorkTaskChecklistItem>();
    public DbSet<WorkTaskDependency> WorkTaskDependencies => Set<WorkTaskDependency>();
    public DbSet<WorkTaskComment> WorkTaskComments => Set<WorkTaskComment>();
    public DbSet<WorkTaskAttachment> WorkTaskAttachments => Set<WorkTaskAttachment>();
    public DbSet<WorkTaskLinkedObject> WorkTaskLinkedObjects => Set<WorkTaskLinkedObject>();
    public DbSet<WorkTaskDocumentLink> WorkTaskDocumentLinks => Set<WorkTaskDocumentLink>();
    public DbSet<WorkTaskActivityEvent> WorkTaskActivityEvents => Set<WorkTaskActivityEvent>();
    public DbSet<WorkTaskChangeHistory> WorkTaskChangeHistories => Set<WorkTaskChangeHistory>();
    public DbSet<WorkTaskWorkflowIntegrationPoint> WorkTaskWorkflowIntegrationPoints => Set<WorkTaskWorkflowIntegrationPoint>();

    // Workflows
    public DbSet<WorkflowCategory> WorkflowCategories => Set<WorkflowCategory>();
    public DbSet<WorkflowTemplate> WorkflowTemplates => Set<WorkflowTemplate>();
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<WorkflowVersion> WorkflowVersions => Set<WorkflowVersion>();
    public DbSet<WorkflowNode> WorkflowNodes => Set<WorkflowNode>();
    public DbSet<WorkflowEdge> WorkflowEdges => Set<WorkflowEdge>();
    public DbSet<WorkflowInstance> WorkflowInstances => Set<WorkflowInstance>();
    public DbSet<WorkflowLinkedObject> WorkflowLinkedObjects => Set<WorkflowLinkedObject>();
    public DbSet<WorkflowStepExecution> WorkflowStepExecutions => Set<WorkflowStepExecution>();
    public DbSet<WorkflowExecutionEvent> WorkflowExecutionEvents => Set<WorkflowExecutionEvent>();
    public DbSet<WorkflowApprovalRequest> WorkflowApprovalRequests => Set<WorkflowApprovalRequest>();
    public DbSet<WorkflowApprovalAssignee> WorkflowApprovalAssignees => Set<WorkflowApprovalAssignee>();
    public DbSet<WorkflowApprovalRecord> WorkflowApprovalRecords => Set<WorkflowApprovalRecord>();
    public DbSet<WorkflowDesignerSnapshot> WorkflowDesignerSnapshots => Set<WorkflowDesignerSnapshot>();
    public DbSet<WorkflowSimulationSession> WorkflowSimulationSessions => Set<WorkflowSimulationSession>();

    // Background jobs
    public DbSet<BackgroundJobDefinition> BackgroundJobDefinitions => Set<BackgroundJobDefinition>();
    public DbSet<BackgroundJobSchedule> BackgroundJobSchedules => Set<BackgroundJobSchedule>();
    public DbSet<BackgroundJobRetryPolicy> BackgroundJobRetryPolicies => Set<BackgroundJobRetryPolicy>();
    public DbSet<BackgroundJobExecution> BackgroundJobExecutions => Set<BackgroundJobExecution>();
    public DbSet<BackgroundJobExecutionAttempt> BackgroundJobExecutionAttempts => Set<BackgroundJobExecutionAttempt>();
    public DbSet<BackgroundJobDeadLetterItem> BackgroundJobDeadLetterItems => Set<BackgroundJobDeadLetterItem>();

    // Notifications
    public DbSet<NotificationTypeDefinition> NotificationTypes => Set<NotificationTypeDefinition>();
    public DbSet<NotificationCategoryDefinition> NotificationCategories => Set<NotificationCategoryDefinition>();
    public DbSet<NotificationMessage> Notifications => Set<NotificationMessage>();
    public DbSet<NotificationInboxItem> NotificationInboxItems => Set<NotificationInboxItem>();
    public DbSet<NotificationDelivery> NotificationDeliveries => Set<NotificationDelivery>();
    public DbSet<NotificationUserPreference> NotificationUserPreferences => Set<NotificationUserPreference>();

    // Documents
    public DbSet<DocumentCategoryDefinition> DocumentCategories => Set<DocumentCategoryDefinition>();
    public DbSet<DocumentTypeDefinition> DocumentTypes => Set<DocumentTypeDefinition>();
    public DbSet<DocumentTemplateDefinition> DocumentTemplates => Set<DocumentTemplateDefinition>();
    public DbSet<DocumentTagDefinition> DocumentTags => Set<DocumentTagDefinition>();
    public DbSet<DocumentTagAssignment> DocumentTagAssignments => Set<DocumentTagAssignment>();
    public DbSet<DocumentMetadata> DocumentMetadataEntries => Set<DocumentMetadata>();
    public DbSet<DocumentFavorite> DocumentFavorites => Set<DocumentFavorite>();
    public DbSet<DocumentRecentAccess> DocumentRecentAccesses => Set<DocumentRecentAccess>();
    public DbSet<DocumentShareLink> DocumentShareLinks => Set<DocumentShareLink>();
    public DbSet<DocumentCheckout> DocumentCheckouts => Set<DocumentCheckout>();
    public DbSet<DocumentDepartmentGrant> DocumentDepartmentGrants => Set<DocumentDepartmentGrant>();
    public DbSet<DocumentAuditEntry> DocumentAuditEntries => Set<DocumentAuditEntry>();

    // Microsoft 365
    public DbSet<MicrosoftTenantRegistration> MicrosoftTenantRegistrations => Set<MicrosoftTenantRegistration>();
    public DbSet<MicrosoftUserConnection> MicrosoftUserConnections => Set<MicrosoftUserConnection>();
    public DbSet<MicrosoftSyncJob> MicrosoftSyncJobs => Set<MicrosoftSyncJob>();
    public DbSet<MicrosoftApiCallLog> MicrosoftApiCallLogs => Set<MicrosoftApiCallLog>();
    public DbSet<MicrosoftProviderHealthRecord> MicrosoftProviderHealthRecords => Set<MicrosoftProviderHealthRecord>();
    public DbSet<MicrosoftOutlookEventLink> MicrosoftOutlookEventLinks => Set<MicrosoftOutlookEventLink>();
    public DbSet<MicrosoftSharePointItemLink> MicrosoftSharePointItemLinks => Set<MicrosoftSharePointItemLink>();
    public DbSet<MicrosoftOneDriveFolderLink> MicrosoftOneDriveFolderLinks => Set<MicrosoftOneDriveFolderLink>();
    public DbSet<MicrosoftMailQueueItem> MicrosoftMailQueueItems => Set<MicrosoftMailQueueItem>();

    // Analytics
    public DbSet<AnalyticsKpiDefinition> AnalyticsKpiDefinitions => Set<AnalyticsKpiDefinition>();
    public DbSet<AnalyticsScheduledReport> AnalyticsScheduledReports => Set<AnalyticsScheduledReport>();
    public DbSet<AnalyticsDashboardAccessLog> AnalyticsDashboardAccessLogs => Set<AnalyticsDashboardAccessLog>();

    // Search
    public DbSet<SearchIndexEntry> SearchIndexEntries => Set<SearchIndexEntry>();
    public DbSet<SearchHistoryEntry> SearchHistoryEntries => Set<SearchHistoryEntry>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
    public DbSet<SearchIndexState> SearchIndexStates => Set<SearchIndexState>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = CollectDomainEvents();

        var result = await base.SaveChangesAsync(cancellationToken);

        await _domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);

        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("users");
            entity.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.LastName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        });

        modelBuilder.Entity<IdentityRole<Guid>>().ToTable("identity_roles");
        modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("identity_user_roles");
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("identity_user_claims");
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("identity_user_logins");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("identity_user_tokens");
        modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("identity_role_claims");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    private List<SharedKernel.Events.IDomainEvent> CollectDomainEvents()
    {
        var domainEvents = ChangeTracker
            .Entries<SharedKernel.Entities.BaseEntity>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        ChangeTracker
            .Entries<SharedKernel.Entities.BaseEntity>()
            .Select(entry => entry.Entity)
            .ToList()
            .ForEach(entity => entity.ClearDomainEvents());

        return domainEvents;
    }
}
