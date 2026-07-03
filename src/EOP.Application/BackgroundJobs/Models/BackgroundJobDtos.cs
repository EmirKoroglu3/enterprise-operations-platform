using EOP.Domain.BackgroundJobs.Enums;

namespace EOP.Application.BackgroundJobs.Models;

// Job definitions (CRUD, list, detail)

public sealed record BackgroundJobDefinitionListItemDto(
    Guid Id,
    string Name,
    string Code,
    string HandlerKey,
    BackgroundJobDefinitionStatus Status,
    BackgroundJobScheduleType DefaultScheduleType,
    Guid? DefaultRetryPolicyId,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record BackgroundJobDefinitionDetailDto(
    Guid Id,
    string Name,
    string Code,
    string? Description,
    string HandlerKey,
    string? DefaultPayloadJson,
    BackgroundJobDefinitionStatus Status,
    BackgroundJobScheduleType DefaultScheduleType,
    Guid? DefaultRetryPolicyId,
    bool IsActive,
    IReadOnlyList<BackgroundJobScheduleSummaryDto> ActiveSchedules,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record BackgroundJobScheduleSummaryDto(
    Guid Id,
    BackgroundJobScheduleType ScheduleType,
    DateTimeOffset? NextRunAt,
    bool IsActive);

public sealed record CreateBackgroundJobDefinitionRequest(
    string Name,
    string Code,
    string HandlerKey,
    string? Description = null,
    string? DefaultPayloadJson = null,
    BackgroundJobScheduleType DefaultScheduleType = BackgroundJobScheduleType.OneTime,
    Guid? DefaultRetryPolicyId = null);

public sealed record UpdateBackgroundJobDefinitionRequest(
    string Name,
    string Code,
    string HandlerKey,
    string? Description,
    string? DefaultPayloadJson,
    BackgroundJobScheduleType DefaultScheduleType,
    Guid? DefaultRetryPolicyId,
    bool IsActive);

// Schedule requests

public sealed record ScheduleOneTimeBackgroundJobRequest(
    string HandlerKey,
    string? PayloadJson = null,
    Guid? JobDefinitionId = null,
    BackgroundJobSourceType SourceType = BackgroundJobSourceType.Manual,
    string? CorrelationId = null);

public sealed record ScheduleDelayedBackgroundJobRequest(
    string HandlerKey,
    TimeSpan Delay,
    string? PayloadJson = null,
    Guid? JobDefinitionId = null,
    BackgroundJobSourceType SourceType = BackgroundJobSourceType.Manual,
    string? CorrelationId = null);

public sealed record ScheduleRecurringBackgroundJobRequest(
    string HandlerKey,
    TimeSpan Interval,
    string? PayloadJson = null,
    Guid? JobDefinitionId = null,
    DateTimeOffset? StartAt = null,
    DateTimeOffset? EndAt = null,
    BackgroundJobSourceType SourceType = BackgroundJobSourceType.Scheduled,
    string? CorrelationId = null);

public sealed record ScheduleCronBackgroundJobRequest(
    string HandlerKey,
    string CronExpression,
    string? TimeZoneId = null,
    string? PayloadJson = null,
    Guid? JobDefinitionId = null,
    DateTimeOffset? StartAt = null,
    DateTimeOffset? EndAt = null,
    BackgroundJobSourceType SourceType = BackgroundJobSourceType.Scheduled,
    string? CorrelationId = null);

// Retry policies

public sealed record BackgroundJobRetryPolicyDto(
    Guid Id,
    string Name,
    string? Description,
    int MaxAttempts,
    BackgroundJobRetryBackoffType BackoffType,
    int InitialDelaySeconds,
    int MaxDelaySeconds,
    double BackoffMultiplier,
    bool IsActive);

public sealed record CreateBackgroundJobRetryPolicyRequest(
    string Name,
    string? Description = null,
    int MaxAttempts = 3,
    BackgroundJobRetryBackoffType BackoffType = BackgroundJobRetryBackoffType.Exponential,
    int InitialDelaySeconds = 30,
    int MaxDelaySeconds = 3600,
    double BackoffMultiplier = 2.0);

public sealed record UpdateBackgroundJobRetryPolicyRequest(
    string Name,
    string? Description,
    int MaxAttempts,
    BackgroundJobRetryBackoffType BackoffType,
    int InitialDelaySeconds,
    int MaxDelaySeconds,
    double BackoffMultiplier,
    bool IsActive);

// Executions & history

public sealed record BackgroundJobExecutionListItemDto(
    Guid Id,
    Guid? JobDefinitionId,
    string HandlerKey,
    BackgroundJobExecutionState State,
    BackgroundJobScheduleType ScheduleType,
    BackgroundJobSourceType SourceType,
    int AttemptCount,
    int MaxAttempts,
    string? CorrelationId,
    string? ExternalJobId,
    string? LastErrorMessage,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? NextRetryAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt);

public sealed record BackgroundJobExecutionDetailDto(
    Guid Id,
    Guid? JobDefinitionId,
    string HandlerKey,
    string? PayloadJson,
    BackgroundJobExecutionState State,
    BackgroundJobScheduleType ScheduleType,
    BackgroundJobSourceType SourceType,
    Guid? RetryPolicyId,
    int AttemptCount,
    int MaxAttempts,
    string? CorrelationId,
    string? ExternalJobId,
    string? LastErrorMessage,
    string? LastErrorDetailsJson,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? NextRetryAt,
    IReadOnlyList<BackgroundJobExecutionAttemptDto> Attempts,
    DateTimeOffset CreatedAt);

public sealed record BackgroundJobExecutionAttemptDto(
    int AttemptNumber,
    BackgroundJobExecutionState State,
    string? ErrorMessage,
    DateTimeOffset StartedAt,
    DateTimeOffset? CompletedAt,
    TimeSpan? Duration);

public sealed record BackgroundJobExecutionSearchFilter(
    Guid? JobDefinitionId = null,
    string? HandlerKey = null,
    BackgroundJobExecutionState? State = null,
    BackgroundJobScheduleType? ScheduleType = null,
    BackgroundJobSourceType? SourceType = null,
    string? CorrelationId = null,
    DateTimeOffset? ScheduledFrom = null,
    DateTimeOffset? ScheduledTo = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

public sealed record BackgroundJobDefinitionSearchFilter(
    BackgroundJobDefinitionStatus? Status = null,
    BackgroundJobScheduleType? DefaultScheduleType = null,
    string? HandlerKey = null,
    bool? IsActive = null,
    string? Keywords = null);

// Dead letter queue

public sealed record BackgroundJobDeadLetterItemDto(
    Guid Id,
    Guid ExecutionId,
    string HandlerKey,
    string? PayloadJson,
    string? CorrelationId,
    string ErrorMessage,
    string? ErrorDetailsJson,
    int AttemptCount,
    DateTimeOffset DeadLetteredAt,
    DateTimeOffset OriginalScheduledAt);

public sealed record BackgroundJobDeadLetterSearchFilter(
    string? HandlerKey = null,
    string? CorrelationId = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Keywords = null);

// Dashboard widgets

public sealed record BackgroundJobDashboardDto(
    BackgroundJobActiveWidgetDto Active,
    BackgroundJobFailedWidgetDto Failed,
    BackgroundJobPendingWidgetDto Pending,
    BackgroundJobWorkflowDelaysWidgetDto WorkflowDelays,
    BackgroundJobSlaViolationsWidgetDto SlaViolations,
    IReadOnlyList<BackgroundJobCountByStateDto> ByState,
    IReadOnlyList<BackgroundJobCountByScheduleTypeDto> ByScheduleType,
    IReadOnlyList<BackgroundJobCountBySourceDto> BySource);

public sealed record BackgroundJobCountByStateDto(BackgroundJobExecutionState State, int Count);
public sealed record BackgroundJobCountByScheduleTypeDto(BackgroundJobScheduleType ScheduleType, int Count);
public sealed record BackgroundJobCountBySourceDto(BackgroundJobSourceType SourceType, int Count);

public sealed record BackgroundJobSchedulerDashboardDto(
    int TotalScheduled,
    int EnabledCount,
    int DisabledCount,
    int RecurringCount,
    int CronCount,
    int DelayedCount,
    IReadOnlyList<BackgroundJobSchedulerItemDto> Items);

public sealed record BackgroundJobSchedulerItemDto(
    Guid Id,
    string RecurringJobId,
    string DefinitionKey,
    string HandlerKey,
    string? DisplayName,
    BackgroundJobScheduleType ScheduleType,
    string? CronExpression,
    int? IntervalSeconds,
    DateTimeOffset? NextExecutionAt,
    DateTimeOffset? LastExecutionAt,
    bool IsEnabled,
    BackgroundJobPriority Priority);

public sealed record BackgroundJobActiveWidgetDto(
    int TotalCount,
    IReadOnlyList<BackgroundJobExecutionListItemDto> RecentItems);

public sealed record BackgroundJobFailedWidgetDto(
    int TotalCount,
    int Last24HoursCount,
    IReadOnlyList<BackgroundJobExecutionListItemDto> RecentItems);

public sealed record BackgroundJobPendingWidgetDto(
    int TotalCount,
    int OverdueCount,
    IReadOnlyList<BackgroundJobExecutionListItemDto> UpcomingItems);

public sealed record BackgroundJobWorkflowDelaysWidgetDto(
    int TotalCount,
    IReadOnlyList<BackgroundJobWorkflowDelayItemDto> Items);

public sealed record BackgroundJobWorkflowDelayItemDto(
    Guid ExecutionId,
    Guid WorkflowInstanceId,
    Guid? WorkflowNodeId,
    DateTimeOffset ScheduledAt,
    TimeSpan RemainingDelay);

public sealed record BackgroundJobSlaViolationsWidgetDto(
    int TotalCount,
    IReadOnlyList<BackgroundJobSlaViolationItemDto> Items);

public sealed record BackgroundJobSlaViolationItemDto(
    Guid ExecutionId,
    string HandlerKey,
    string? CorrelationId,
    DateTimeOffset ViolatedAt,
    string? Details);

// Monitoring

public sealed record BackgroundJobMonitoringDto(
    IReadOnlyList<BackgroundJobRunningItemDto> RunningJobs,
    IReadOnlyList<BackgroundJobFailedMonitoringItemDto> FailedJobs,
    IReadOnlyList<BackgroundJobRetryQueueItemDto> RetryQueue);

public sealed record BackgroundJobRunningItemDto(
    Guid ExecutionId,
    string HandlerKey,
    string? CorrelationId,
    DateTimeOffset StartedAt,
    TimeSpan RunningDuration,
    int AttemptNumber);

public sealed record BackgroundJobFailedMonitoringItemDto(
    Guid ExecutionId,
    string HandlerKey,
    string? CorrelationId,
    string ErrorMessage,
    DateTimeOffset FailedAt,
    int AttemptCount,
    int MaxAttempts,
    bool CanRetry);

public sealed record BackgroundJobRetryQueueItemDto(
    Guid ExecutionId,
    string HandlerKey,
    string? CorrelationId,
    int AttemptNumber,
    int MaxAttempts,
    DateTimeOffset? NextRetryAt,
    string? LastErrorMessage);

public sealed record BackgroundJobMonitoringFilter(
    string? HandlerKey = null,
    BackgroundJobSourceType? SourceType = null,
    int? MaxItems = null);

// Workflow job scheduling helpers

public sealed record ScheduleWorkflowDelayJobRequest(
    Guid WorkflowInstanceId,
    Guid WorkflowNodeId,
    TimeSpan Delay,
    string? PayloadJson = null,
    string? CorrelationId = null);

public sealed record ScheduleWorkflowReminderJobRequest(
    Guid WorkflowInstanceId,
    Guid? ApprovalRequestId,
    DateTimeOffset RemindAt,
    string? PayloadJson = null,
    string? CorrelationId = null);

public sealed record ScheduleWorkflowTimeoutJobRequest(
    Guid WorkflowInstanceId,
    Guid? ApprovalRequestId,
    DateTimeOffset TimeoutAt,
    string? PayloadJson = null,
    string? CorrelationId = null);

public sealed record ScheduleWorkflowEscalationJobRequest(
    Guid WorkflowInstanceId,
    Guid? ApprovalRequestId,
    DateTimeOffset EscalateAt,
    string? PayloadJson = null,
    string? CorrelationId = null);
