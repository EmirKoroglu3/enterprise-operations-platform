using EOP.Application.Administration.Common;
using EOP.Application.BackgroundJobs.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.BackgroundJobs;

public interface IBackgroundJobService
{
    // Definitions

    Task<Result<PaginatedList<BackgroundJobDefinitionListItemDto>>> SearchDefinitionsAsync(
        PaginationRequest pagination,
        BackgroundJobDefinitionSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<BackgroundJobDefinitionDetailDto>> GetDefinitionByIdAsync(Guid jobDefinitionId, CancellationToken ct = default);

    Task<Result<Guid>> CreateDefinitionAsync(CreateBackgroundJobDefinitionRequest request, CancellationToken ct = default);

    Task<Result> UpdateDefinitionAsync(Guid jobDefinitionId, UpdateBackgroundJobDefinitionRequest request, CancellationToken ct = default);

    Task<Result> DeleteDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default);

    Task<Result> ActivateDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default);

    Task<Result> DeactivateDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default);

    // Scheduling

    Task<Result<Guid>> ScheduleOneTimeAsync(ScheduleOneTimeBackgroundJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleDelayedAsync(ScheduleDelayedBackgroundJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleRecurringAsync(ScheduleRecurringBackgroundJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleCronAsync(ScheduleCronBackgroundJobRequest request, CancellationToken ct = default);

    Task<Result> CancelExecutionAsync(Guid executionId, string? reason = null, CancellationToken ct = default);

    Task<Result> RetryExecutionAsync(Guid executionId, CancellationToken ct = default);

    // Workflow helpers

    Task<Result<Guid>> ScheduleWorkflowDelayAsync(ScheduleWorkflowDelayJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleWorkflowReminderAsync(ScheduleWorkflowReminderJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleWorkflowTimeoutAsync(ScheduleWorkflowTimeoutJobRequest request, CancellationToken ct = default);

    Task<Result<Guid>> ScheduleWorkflowEscalationAsync(ScheduleWorkflowEscalationJobRequest request, CancellationToken ct = default);

    // Executions & history

    Task<Result<PaginatedList<BackgroundJobExecutionListItemDto>>> SearchExecutionsAsync(
        PaginationRequest pagination,
        BackgroundJobExecutionSearchFilter filter,
        CancellationToken ct = default);

    Task<Result<BackgroundJobExecutionDetailDto>> GetExecutionByIdAsync(Guid executionId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackgroundJobExecutionAttemptDto>>> GetExecutionAttemptsAsync(
        Guid executionId,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackgroundJobExecutionListItemDto>>> GetExecutionHistoryAsync(
        Guid? jobDefinitionId,
        string? correlationId,
        int? maxItems = null,
        CancellationToken ct = default);

    // Dead letter queue

    Task<Result<PaginatedList<BackgroundJobDeadLetterItemDto>>> SearchDeadLetterQueueAsync(
        PaginationRequest pagination,
        BackgroundJobDeadLetterSearchFilter filter,
        CancellationToken ct = default);

    Task<Result> DeleteDeadLetterItemAsync(Guid deadLetterItemId, CancellationToken ct = default);

    Task<Result> RetryDeadLetterItemAsync(Guid deadLetterItemId, CancellationToken ct = default);

    // Dashboard & monitoring

    Task<Result<BackgroundJobDashboardDto>> GetDashboardAsync(CancellationToken ct = default);

    Task<Result<BackgroundJobSchedulerDashboardDto>> GetSchedulerDashboardAsync(CancellationToken ct = default);

    Task<Result<BackgroundJobMonitoringDto>> GetMonitoringAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackgroundJobRunningItemDto>>> GetRunningJobsAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>> GetFailedJobsAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackgroundJobRetryQueueItemDto>>> GetRetryQueueAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default);

    // Retry policy catalog

    Task<Result<IReadOnlyList<BackgroundJobRetryPolicyDto>>> GetRetryPoliciesAsync(CancellationToken ct = default);

    Task<Result<BackgroundJobRetryPolicyDto>> GetRetryPolicyByIdAsync(Guid retryPolicyId, CancellationToken ct = default);

    Task<Result<Guid>> CreateRetryPolicyAsync(CreateBackgroundJobRetryPolicyRequest request, CancellationToken ct = default);

    Task<Result> UpdateRetryPolicyAsync(Guid retryPolicyId, UpdateBackgroundJobRetryPolicyRequest request, CancellationToken ct = default);

    Task<Result> DeleteRetryPolicyAsync(Guid retryPolicyId, CancellationToken ct = default);
}
