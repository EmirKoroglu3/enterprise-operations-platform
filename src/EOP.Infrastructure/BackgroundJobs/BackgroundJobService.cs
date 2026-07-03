using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.BackgroundJobs;
using EOP.Application.BackgroundJobs.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.BackgroundJobs;

internal sealed class BackgroundJobService : IBackgroundJobService
{
    private const string JobsReadPermission = "jobs.read";
    private const string JobsManagePermission = "jobs.manage";
    private const string JobsMonitorPermission = "jobs.monitor";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly BackgroundJobExecutor _executor;

    public BackgroundJobService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        IBackgroundJobScheduler scheduler,
        BackgroundJobExecutor executor)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;
        _scheduler = scheduler;
        _executor = executor;
    }

    public async Task<Result<PaginatedList<BackgroundJobDefinitionListItemDto>>> SearchDefinitionsAsync(
        PaginationRequest pagination,
        BackgroundJobDefinitionSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<BackgroundJobDefinitionListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<BackgroundJobDefinitionListItemDto>>();
        }

        var query = _dbContext.BackgroundJobDefinitions.AsNoTracking().Where(d => d.TenantId == tenantId);

        if (filter.Status.HasValue)
        {
            query = query.Where(d => d.Status == filter.Status.Value);
        }

        if (filter.DefaultScheduleType.HasValue)
        {
            query = query.Where(d => d.DefaultScheduleType == filter.DefaultScheduleType.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.HandlerKey))
        {
            query = query.Where(d => d.HandlerKey == filter.HandlerKey.Trim());
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(d => d.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(d =>
                EF.Functions.ILike(d.Name, $"%{kw}%") ||
                EF.Functions.ILike(d.Code, $"%{kw}%") ||
                EF.Functions.ILike(d.HandlerKey, $"%{kw}%"));
        }

        var projected = query
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new BackgroundJobDefinitionListItemDto(
                d.Id,
                d.Name,
                d.Code,
                d.HandlerKey,
                d.Status,
                d.DefaultScheduleType,
                d.DefaultRetryPolicyId,
                d.IsActive,
                d.CreatedAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<BackgroundJobDefinitionDetailDto>> GetDefinitionByIdAsync(Guid jobDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<BackgroundJobDefinitionDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<BackgroundJobDefinitionDetailDto>();
        }

        var definition = await _dbContext.BackgroundJobDefinitions
            .AsNoTracking()
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure<BackgroundJobDefinitionDetailDto>(
                Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        return Result.Success(MapDefinitionDetail(definition));
    }

    public async Task<Result<Guid>> CreateDefinitionAsync(CreateBackgroundJobDefinitionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        var codeExists = await _dbContext.BackgroundJobDefinitions
            .AnyAsync(d => d.TenantId == tenantId && d.Code == request.Code.Trim(), ct);

        if (codeExists)
        {
            return Result.Failure<Guid>(Error.Conflict("Jobs.DuplicateCode", "A job definition with this code already exists."));
        }

        var now = _dateTimeProvider.UtcNow;
        var definition = BackgroundJobDefinition.Create(
            tenantId,
            request.Name,
            request.Code,
            request.HandlerKey,
            userId,
            now,
            request.Description,
            request.DefaultPayloadJson,
            request.DefaultScheduleType,
            request.DefaultRetryPolicyId);

        _dbContext.BackgroundJobDefinitions.Add(definition);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(definition.Id);
    }

    public async Task<Result> UpdateDefinitionAsync(Guid jobDefinitionId, UpdateBackgroundJobDefinitionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var definition = await _dbContext.BackgroundJobDefinitions
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        var codeExists = await _dbContext.BackgroundJobDefinitions
            .AnyAsync(d => d.TenantId == tenantId && d.Code == request.Code.Trim() && d.Id != jobDefinitionId, ct);

        if (codeExists)
        {
            return Result.Failure(Error.Conflict("Jobs.DuplicateCode", "A job definition with this code already exists."));
        }

        definition.Update(
            request.Name,
            request.Code,
            request.HandlerKey,
            request.Description,
            request.DefaultPayloadJson,
            request.DefaultScheduleType,
            request.DefaultRetryPolicyId,
            request.IsActive,
            userId,
            _dateTimeProvider.UtcNow);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> DeleteDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var definition = await _dbContext.BackgroundJobDefinitions
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        foreach (var schedule in definition.Schedules.Where(s => !string.IsNullOrWhiteSpace(s.ExternalRecurringJobId)))
        {
            _scheduler.RemoveRecurring(schedule.ExternalRecurringJobId!);
        }

        definition.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ActivateDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var definition = await _dbContext.BackgroundJobDefinitions
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        definition.Activate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> DeactivateDefinitionAsync(Guid jobDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var definition = await _dbContext.BackgroundJobDefinitions
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        foreach (var schedule in definition.Schedules.Where(s => s.IsActive && !string.IsNullOrWhiteSpace(s.ExternalRecurringJobId)))
        {
            _scheduler.RemoveRecurring(schedule.ExternalRecurringJobId!);
            schedule.Deactivate(userId, _dateTimeProvider.UtcNow);
        }

        definition.Deactivate(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> ScheduleOneTimeAsync(ScheduleOneTimeBackgroundJobRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        return await CreateAndEnqueueExecutionAsync(
            tenantId,
            userId,
            request.HandlerKey,
            BackgroundJobScheduleType.OneTime,
            request.SourceType,
            request.PayloadJson,
            request.JobDefinitionId,
            request.CorrelationId,
            scheduledAt: _dateTimeProvider.UtcNow,
            ct);
    }

    public async Task<Result<Guid>> ScheduleDelayedAsync(ScheduleDelayedBackgroundJobRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        var scheduledAt = _dateTimeProvider.UtcNow.Add(request.Delay);
        var result = await CreateAndEnqueueExecutionAsync(
            tenantId,
            userId,
            request.HandlerKey,
            BackgroundJobScheduleType.Delayed,
            request.SourceType,
            request.PayloadJson,
            request.JobDefinitionId,
            request.CorrelationId,
            scheduledAt,
            ct,
            request.Delay);

        return result;
    }

    public async Task<Result<Guid>> ScheduleRecurringAsync(ScheduleRecurringBackgroundJobRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        var definition = await ResolveDefinitionAsync(tenantId, request.JobDefinitionId, request.HandlerKey, ct);
        if (definition is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        var now = _dateTimeProvider.UtcNow;
        var nextRunAt = request.StartAt ?? now.Add(request.Interval);
        var schedule = definition.AddSchedule(
            BackgroundJobScheduleType.Recurring,
            userId,
            now,
            interval: request.Interval,
            startAt: request.StartAt,
            endAt: request.EndAt,
            payloadJson: request.PayloadJson,
            nextRunAt: nextRunAt);

        var recurringJobId = $"eop-recurring-{schedule.Id:N}";
        var cron = IntervalToCron(request.Interval);
        _scheduler.AddOrUpdateRecurring(
            recurringJobId,
            cron,
            () => _executor.ExecuteScheduledAsync(schedule.Id));

        schedule.SetExternalRecurringJobId(recurringJobId, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(schedule.Id);
    }

    public async Task<Result<Guid>> ScheduleCronAsync(ScheduleCronBackgroundJobRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        var definition = await ResolveDefinitionAsync(tenantId, request.JobDefinitionId, request.HandlerKey, ct);
        if (definition is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
        }

        var now = _dateTimeProvider.UtcNow;
        var schedule = definition.AddSchedule(
            BackgroundJobScheduleType.Cron,
            userId,
            now,
            cronExpression: request.CronExpression,
            timeZoneId: request.TimeZoneId,
            startAt: request.StartAt,
            endAt: request.EndAt,
            payloadJson: request.PayloadJson,
            nextRunAt: request.StartAt ?? now);

        var recurringJobId = $"eop-cron-{schedule.Id:N}";
        _scheduler.AddOrUpdateRecurring(
            recurringJobId,
            request.CronExpression,
            () => _executor.ExecuteScheduledAsync(schedule.Id));

        schedule.SetExternalRecurringJobId(recurringJobId, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(schedule.Id);
    }

    public async Task<Result> CancelExecutionAsync(Guid executionId, string? reason = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var execution = await _dbContext.BackgroundJobExecutions
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == executionId, ct);

        if (execution is null)
        {
            return Result.Failure(Error.NotFound("Jobs.ExecutionNotFound", "Background job execution was not found."));
        }

        if (!string.IsNullOrWhiteSpace(execution.ExternalJobId))
        {
            _scheduler.Delete(execution.ExternalJobId);
        }

        execution.MarkCancelled(reason, _dateTimeProvider.UtcNow, userId);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RetryExecutionAsync(Guid executionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var execution = await _dbContext.BackgroundJobExecutions
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == executionId, ct);

        if (execution is null)
        {
            return Result.Failure(Error.NotFound("Jobs.ExecutionNotFound", "Background job execution was not found."));
        }

        if (execution.State is not (BackgroundJobExecutionState.Failed or BackgroundJobExecutionState.DeadLettered or BackgroundJobExecutionState.Retrying))
        {
            return Result.Failure(Error.Validation("Jobs.InvalidRetryState", "Only failed or dead-lettered executions can be retried."));
        }

        var now = _dateTimeProvider.UtcNow;
        execution.PrepareForManualRetry(now, userId);
        var externalJobId = _scheduler.Enqueue(() => _executor.ExecuteAsync(execution.Id));
        execution.SetExternalJobId(externalJobId, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public Task<Result<Guid>> ScheduleWorkflowDelayAsync(ScheduleWorkflowDelayJobRequest request, CancellationToken ct = default) =>
        ScheduleDelayedAsync(
            new ScheduleDelayedBackgroundJobRequest(
                BackgroundJobHandlerKeys.Workflow.DelayedTransition,
                request.Delay,
                request.PayloadJson ?? SerializeWorkflowPayload(request.WorkflowInstanceId, request.WorkflowNodeId, null),
                SourceType: BackgroundJobSourceType.Workflow,
                CorrelationId: request.CorrelationId),
            ct);

    public Task<Result<Guid>> ScheduleWorkflowReminderAsync(ScheduleWorkflowReminderJobRequest request, CancellationToken ct = default)
    {
        var delay = request.RemindAt - _dateTimeProvider.UtcNow;
        if (delay < TimeSpan.Zero)
        {
            delay = TimeSpan.Zero;
        }

        return ScheduleDelayedAsync(
            new ScheduleDelayedBackgroundJobRequest(
                BackgroundJobHandlerKeys.Workflow.Reminder,
                delay,
                request.PayloadJson ?? SerializeWorkflowPayload(request.WorkflowInstanceId, null, request.ApprovalRequestId),
                SourceType: BackgroundJobSourceType.Workflow,
                CorrelationId: request.CorrelationId),
            ct);
    }

    public Task<Result<Guid>> ScheduleWorkflowTimeoutAsync(ScheduleWorkflowTimeoutJobRequest request, CancellationToken ct = default)
    {
        var delay = request.TimeoutAt - _dateTimeProvider.UtcNow;
        if (delay < TimeSpan.Zero)
        {
            delay = TimeSpan.Zero;
        }

        return ScheduleDelayedAsync(
            new ScheduleDelayedBackgroundJobRequest(
                BackgroundJobHandlerKeys.Workflow.Timeout,
                delay,
                request.PayloadJson ?? SerializeWorkflowPayload(request.WorkflowInstanceId, null, request.ApprovalRequestId),
                SourceType: BackgroundJobSourceType.Workflow,
                CorrelationId: request.CorrelationId),
            ct);
    }

    public Task<Result<Guid>> ScheduleWorkflowEscalationAsync(ScheduleWorkflowEscalationJobRequest request, CancellationToken ct = default)
    {
        var delay = request.EscalateAt - _dateTimeProvider.UtcNow;
        if (delay < TimeSpan.Zero)
        {
            delay = TimeSpan.Zero;
        }

        return ScheduleDelayedAsync(
            new ScheduleDelayedBackgroundJobRequest(
                BackgroundJobHandlerKeys.Workflow.Escalation,
                delay,
                request.PayloadJson ?? SerializeWorkflowPayload(request.WorkflowInstanceId, null, request.ApprovalRequestId),
                SourceType: BackgroundJobSourceType.Workflow,
                CorrelationId: request.CorrelationId),
            ct);
    }

    public async Task<Result<PaginatedList<BackgroundJobExecutionListItemDto>>> SearchExecutionsAsync(
        PaginationRequest pagination,
        BackgroundJobExecutionSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<BackgroundJobExecutionListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<PaginatedList<BackgroundJobExecutionListItemDto>>();
        }

        var query = ApplyExecutionFilter(_dbContext.BackgroundJobExecutions.AsNoTracking().Where(e => e.TenantId == tenantId), filter);
        var projected = query
            .OrderByDescending(e => e.CreatedAt)
            .Select(MapExecutionListItem);

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result<BackgroundJobExecutionDetailDto>> GetExecutionByIdAsync(Guid executionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<BackgroundJobExecutionDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<BackgroundJobExecutionDetailDto>();
        }

        var execution = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Include(e => e.Attempts)
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == executionId, ct);

        if (execution is null)
        {
            return Result.Failure<BackgroundJobExecutionDetailDto>(
                Error.NotFound("Jobs.ExecutionNotFound", "Background job execution was not found."));
        }

        return Result.Success(MapExecutionDetail(execution));
    }

    public async Task<Result<IReadOnlyList<BackgroundJobExecutionAttemptDto>>> GetExecutionAttemptsAsync(
        Guid executionId,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobExecutionAttemptDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<IReadOnlyList<BackgroundJobExecutionAttemptDto>>();
        }

        var execution = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Include(e => e.Attempts)
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Id == executionId, ct);

        if (execution is null)
        {
            return Result.Failure<IReadOnlyList<BackgroundJobExecutionAttemptDto>>(
                Error.NotFound("Jobs.ExecutionNotFound", "Background job execution was not found."));
        }

        var attempts = execution.Attempts
            .OrderBy(a => a.AttemptNumber)
            .Select(a => new BackgroundJobExecutionAttemptDto(
                a.AttemptNumber,
                a.State,
                a.ErrorMessage,
                a.StartedAt,
                a.CompletedAt,
                a.CompletedAt.HasValue ? a.CompletedAt.Value - a.StartedAt : null))
            .ToList();

        return Result.Success<IReadOnlyList<BackgroundJobExecutionAttemptDto>>(attempts);
    }

    public async Task<Result<IReadOnlyList<BackgroundJobExecutionListItemDto>>> GetExecutionHistoryAsync(
        Guid? jobDefinitionId,
        string? correlationId,
        int? maxItems = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobExecutionListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<IReadOnlyList<BackgroundJobExecutionListItemDto>>();
        }

        var query = _dbContext.BackgroundJobExecutions.AsNoTracking().Where(e => e.TenantId == tenantId);

        if (jobDefinitionId.HasValue)
        {
            query = query.Where(e => e.JobDefinitionId == jobDefinitionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            query = query.Where(e => e.CorrelationId == correlationId.Trim());
        }

        query = query.OrderByDescending(e => e.CreatedAt);

        if (maxItems.HasValue)
        {
            query = query.Take(maxItems.Value);
        }

        var items = await query.Select(MapExecutionListItem).ToListAsync(ct);
        return Result.Success<IReadOnlyList<BackgroundJobExecutionListItemDto>>(items);
    }

    public async Task<Result<PaginatedList<BackgroundJobDeadLetterItemDto>>> SearchDeadLetterQueueAsync(
        PaginationRequest pagination,
        BackgroundJobDeadLetterSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<BackgroundJobDeadLetterItemDto>>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<PaginatedList<BackgroundJobDeadLetterItemDto>>();
        }

        var query = _dbContext.BackgroundJobDeadLetterItems.AsNoTracking().Where(d => d.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(filter.HandlerKey))
        {
            query = query.Where(d => d.HandlerKey == filter.HandlerKey.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.CorrelationId))
        {
            query = query.Where(d => d.CorrelationId == filter.CorrelationId.Trim());
        }

        if (filter.From.HasValue)
        {
            query = query.Where(d => d.DeadLetteredAt >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(d => d.DeadLetteredAt <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(d =>
                EF.Functions.ILike(d.HandlerKey, $"%{kw}%") ||
                EF.Functions.ILike(d.ErrorMessage, $"%{kw}%") ||
                (d.CorrelationId != null && EF.Functions.ILike(d.CorrelationId, $"%{kw}%")));
        }

        var projected = query
            .OrderByDescending(d => d.DeadLetteredAt)
            .Select(d => new BackgroundJobDeadLetterItemDto(
                d.Id,
                d.ExecutionId,
                d.HandlerKey,
                d.PayloadJson,
                d.CorrelationId,
                d.ErrorMessage,
                d.ErrorDetailsJson,
                d.AttemptCount,
                d.DeadLetteredAt,
                d.OriginalScheduledAt));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, ct));
    }

    public async Task<Result> DeleteDeadLetterItemAsync(Guid deadLetterItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var item = await _dbContext.BackgroundJobDeadLetterItems
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == deadLetterItemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DeadLetterNotFound", "Dead letter item was not found."));
        }

        item.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RetryDeadLetterItemAsync(Guid deadLetterItemId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var item = await _dbContext.BackgroundJobDeadLetterItems
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == deadLetterItemId, ct);

        if (item is null)
        {
            return Result.Failure(Error.NotFound("Jobs.DeadLetterNotFound", "Dead letter item was not found."));
        }

        return await RetryExecutionAsync(item.ExecutionId, ct);
    }

    public async Task<Result<BackgroundJobDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<BackgroundJobDashboardDto>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<BackgroundJobDashboardDto>();
        }

        var now = _dateTimeProvider.UtcNow;
        var last24Hours = now.AddHours(-24);

        var activeCount = await _dbContext.BackgroundJobExecutions.CountAsync(
            e => e.TenantId == tenantId && (e.State == BackgroundJobExecutionState.Running || e.State == BackgroundJobExecutionState.Queued),
            ct);

        var activeRecent = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId && (e.State == BackgroundJobExecutionState.Running || e.State == BackgroundJobExecutionState.Queued))
            .OrderByDescending(e => e.StartedAt ?? e.CreatedAt)
            .Take(10)
            .Select(MapExecutionListItem)
            .ToListAsync(ct);

        var failedCount = await _dbContext.BackgroundJobExecutions.CountAsync(
            e => e.TenantId == tenantId && e.State == BackgroundJobExecutionState.Failed,
            ct);

        var failedLast24 = await _dbContext.BackgroundJobExecutions.CountAsync(
            e => e.TenantId == tenantId && e.State == BackgroundJobExecutionState.Failed && e.CompletedAt >= last24Hours,
            ct);

        var failedRecent = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId && e.State == BackgroundJobExecutionState.Failed)
            .OrderByDescending(e => e.CompletedAt)
            .Take(10)
            .Select(MapExecutionListItem)
            .ToListAsync(ct);

        var pendingCount = await _dbContext.BackgroundJobExecutions.CountAsync(
            e => e.TenantId == tenantId && (e.State == BackgroundJobExecutionState.Pending || e.State == BackgroundJobExecutionState.Queued || e.State == BackgroundJobExecutionState.Retrying),
            ct);

        var overdueCount = await _dbContext.BackgroundJobExecutions.CountAsync(
            e => e.TenantId == tenantId
                 && (e.State == BackgroundJobExecutionState.Pending || e.State == BackgroundJobExecutionState.Queued || e.State == BackgroundJobExecutionState.Retrying)
                 && e.ScheduledAt.HasValue
                 && e.ScheduledAt < now,
            ct);

        var upcoming = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId && (e.State == BackgroundJobExecutionState.Pending || e.State == BackgroundJobExecutionState.Queued || e.State == BackgroundJobExecutionState.Retrying))
            .OrderBy(e => e.ScheduledAt ?? e.CreatedAt)
            .Take(10)
            .Select(MapExecutionListItem)
            .ToListAsync(ct);

        var workflowDelays = await BuildWorkflowDelayItemsAsync(tenantId, now, ct);
        var slaViolations = await BuildSlaViolationItemsAsync(tenantId, ct);

        var byState = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.State)
            .Select(g => new BackgroundJobCountByStateDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byScheduleType = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.ScheduleType)
            .Select(g => new BackgroundJobCountByScheduleTypeDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var bySource = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.SourceType)
            .Select(g => new BackgroundJobCountBySourceDto(g.Key, g.Count()))
            .ToListAsync(ct);

        return Result.Success(new BackgroundJobDashboardDto(
            new BackgroundJobActiveWidgetDto(activeCount, activeRecent),
            new BackgroundJobFailedWidgetDto(failedCount, failedLast24, failedRecent),
            new BackgroundJobPendingWidgetDto(pendingCount, overdueCount, upcoming),
            new BackgroundJobWorkflowDelaysWidgetDto(workflowDelays.Count, workflowDelays),
            new BackgroundJobSlaViolationsWidgetDto(slaViolations.Count, slaViolations),
            byState,
            byScheduleType,
            bySource));
    }

    public async Task<Result<BackgroundJobSchedulerDashboardDto>> GetSchedulerDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<BackgroundJobSchedulerDashboardDto>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<BackgroundJobSchedulerDashboardDto>();
        }

        var schedules = await (
            from s in _dbContext.BackgroundJobSchedules.AsNoTracking()
            join d in _dbContext.BackgroundJobDefinitions.AsNoTracking()
                on s.JobDefinitionId equals d.Id
            where s.TenantId == tenantId
                  && (s.ScheduleType == BackgroundJobScheduleType.Recurring
                      || s.ScheduleType == BackgroundJobScheduleType.Cron
                      || s.ScheduleType == BackgroundJobScheduleType.Delayed)
            orderby s.NextRunAt
            select new { Schedule = s, Definition = d }).ToListAsync(ct);

        var scheduleIds = schedules.Select(x => x.Schedule.Id).ToHashSet();
        var lastExecutionMap = scheduleIds.Count == 0
            ? new Dictionary<Guid, DateTimeOffset?>()
            : await _dbContext.BackgroundJobExecutions
                .AsNoTracking()
                .Where(e => e.TenantId == tenantId && e.ScheduleId != null && scheduleIds.Contains(e.ScheduleId.Value))
                .GroupBy(e => e.ScheduleId!.Value)
                .Select(g => new
                {
                    ScheduleId = g.Key,
                    LastAt = g.Max(e => e.CompletedAt ?? e.StartedAt ?? e.CreatedAt)
                })
                .ToDictionaryAsync(x => x.ScheduleId, x => (DateTimeOffset?)x.LastAt, ct);

        var items = schedules.Select(x => new BackgroundJobSchedulerItemDto(
            x.Schedule.Id,
            x.Schedule.ExternalRecurringJobId ?? x.Schedule.Id.ToString("N"),
            x.Definition.Code,
            x.Definition.HandlerKey,
            x.Definition.Name,
            x.Schedule.ScheduleType,
            x.Schedule.CronExpression,
            x.Schedule.Interval.HasValue ? (int?)x.Schedule.Interval.Value.TotalSeconds : null,
            x.Schedule.NextRunAt,
            lastExecutionMap.GetValueOrDefault(x.Schedule.Id),
            x.Schedule.IsActive,
            BackgroundJobPriority.Normal)).ToList();

        return Result.Success(new BackgroundJobSchedulerDashboardDto(
            items.Count,
            items.Count(i => i.IsEnabled),
            items.Count(i => !i.IsEnabled),
            items.Count(i => i.ScheduleType == BackgroundJobScheduleType.Recurring),
            items.Count(i => i.ScheduleType == BackgroundJobScheduleType.Cron),
            items.Count(i => i.ScheduleType == BackgroundJobScheduleType.Delayed),
            items));
    }

    public async Task<Result<BackgroundJobMonitoringDto>> GetMonitoringAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default)
    {
        var running = await GetRunningJobsAsync(filter, ct);
        var failed = await GetFailedJobsAsync(filter, ct);
        var retryQueue = await GetRetryQueueAsync(filter, ct);

        if (running.IsFailure || failed.IsFailure || retryQueue.IsFailure)
        {
            return Result.Failure<BackgroundJobMonitoringDto>(running.Error);
        }

        return Result.Success(new BackgroundJobMonitoringDto(running.Value, failed.Value, retryQueue.Value));
    }

    public async Task<Result<IReadOnlyList<BackgroundJobRunningItemDto>>> GetRunningJobsAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobRunningItemDto>>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<IReadOnlyList<BackgroundJobRunningItemDto>>();
        }

        var now = _dateTimeProvider.UtcNow;
        var query = _dbContext.BackgroundJobExecutions.AsNoTracking()
            .Where(e => e.TenantId == tenantId && e.State == BackgroundJobExecutionState.Running);

        query = ApplyMonitoringFilter(query, filter);

        var maxItems = filter?.MaxItems ?? 50;
        var items = await query
            .OrderByDescending(e => e.StartedAt)
            .Take(maxItems)
            .Select(e => new BackgroundJobRunningItemDto(
                e.Id,
                e.HandlerKey,
                e.CorrelationId,
                e.StartedAt ?? e.CreatedAt,
                now - (e.StartedAt ?? e.CreatedAt),
                e.AttemptCount))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<BackgroundJobRunningItemDto>>(items);
    }

    public async Task<Result<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>> GetFailedJobsAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>();
        }

        var query = _dbContext.BackgroundJobExecutions.AsNoTracking()
            .Where(e => e.TenantId == tenantId && (e.State == BackgroundJobExecutionState.Failed || e.State == BackgroundJobExecutionState.DeadLettered));

        query = ApplyMonitoringFilter(query, filter);

        var maxItems = filter?.MaxItems ?? 50;
        var items = await query
            .OrderByDescending(e => e.CompletedAt)
            .Take(maxItems)
            .Select(e => new BackgroundJobFailedMonitoringItemDto(
                e.Id,
                e.HandlerKey,
                e.CorrelationId,
                e.LastErrorMessage ?? "Unknown error",
                e.CompletedAt ?? e.UpdatedAt,
                e.AttemptCount,
                e.MaxAttempts,
                e.AttemptCount < e.MaxAttempts))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<BackgroundJobFailedMonitoringItemDto>>(items);
    }

    public async Task<Result<IReadOnlyList<BackgroundJobRetryQueueItemDto>>> GetRetryQueueAsync(
        BackgroundJobMonitoringFilter? filter = null,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobRetryQueueItemDto>>();
        }

        if (!await HasMonitorAccessAsync(userId, tenantId, ct))
        {
            return MonitorAccessDenied<IReadOnlyList<BackgroundJobRetryQueueItemDto>>();
        }

        var query = _dbContext.BackgroundJobExecutions.AsNoTracking()
            .Where(e => e.TenantId == tenantId && e.State == BackgroundJobExecutionState.Retrying);

        query = ApplyMonitoringFilter(query, filter);

        var maxItems = filter?.MaxItems ?? 50;
        var items = await query
            .OrderBy(e => e.NextRetryAt)
            .Take(maxItems)
            .Select(e => new BackgroundJobRetryQueueItemDto(
                e.Id,
                e.HandlerKey,
                e.CorrelationId,
                e.AttemptCount,
                e.MaxAttempts,
                e.NextRetryAt,
                e.LastErrorMessage))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<BackgroundJobRetryQueueItemDto>>(items);
    }

    public async Task<Result<IReadOnlyList<BackgroundJobRetryPolicyDto>>> GetRetryPoliciesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<BackgroundJobRetryPolicyDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<IReadOnlyList<BackgroundJobRetryPolicyDto>>();
        }

        var policies = await _dbContext.BackgroundJobRetryPolicies
            .AsNoTracking()
            .Where(p => p.TenantId == tenantId)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        var items = policies.Select(MapRetryPolicy).ToList();

        return Result.Success<IReadOnlyList<BackgroundJobRetryPolicyDto>>(items);
    }

    public async Task<Result<BackgroundJobRetryPolicyDto>> GetRetryPolicyByIdAsync(Guid retryPolicyId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<BackgroundJobRetryPolicyDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<BackgroundJobRetryPolicyDto>();
        }

        var policy = await _dbContext.BackgroundJobRetryPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == retryPolicyId, ct);

        if (policy is null)
        {
            return Result.Failure<BackgroundJobRetryPolicyDto>(
                Error.NotFound("Jobs.RetryPolicyNotFound", "Retry policy was not found."));
        }

        return Result.Success(MapRetryPolicy(policy));
    }

    public async Task<Result<Guid>> CreateRetryPolicyAsync(CreateBackgroundJobRetryPolicyRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return AccessDenied<Guid>();
        }

        var now = _dateTimeProvider.UtcNow;
        var policy = BackgroundJobRetryPolicy.Create(
            tenantId,
            request.Name,
            userId,
            now,
            request.Description,
            request.MaxAttempts,
            request.BackoffType,
            request.InitialDelaySeconds,
            request.MaxDelaySeconds,
            request.BackoffMultiplier);

        _dbContext.BackgroundJobRetryPolicies.Add(policy);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(policy.Id);
    }

    public async Task<Result> UpdateRetryPolicyAsync(Guid retryPolicyId, UpdateBackgroundJobRetryPolicyRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var policy = await _dbContext.BackgroundJobRetryPolicies
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == retryPolicyId, ct);

        if (policy is null)
        {
            return Result.Failure(Error.NotFound("Jobs.RetryPolicyNotFound", "Retry policy was not found."));
        }

        policy.Update(
            request.Name,
            request.Description,
            request.MaxAttempts,
            request.BackoffType,
            request.InitialDelaySeconds,
            request.MaxDelaySeconds,
            request.BackoffMultiplier,
            request.IsActive,
            userId,
            _dateTimeProvider.UtcNow);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> DeleteRetryPolicyAsync(Guid retryPolicyId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return ManageAccessDenied();
        }

        var policy = await _dbContext.BackgroundJobRetryPolicies
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.Id == retryPolicyId, ct);

        if (policy is null)
        {
            return Result.Failure(Error.NotFound("Jobs.RetryPolicyNotFound", "Retry policy was not found."));
        }

        policy.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<Result<Guid>> CreateAndEnqueueExecutionAsync(
        Guid tenantId,
        Guid userId,
        string handlerKey,
        BackgroundJobScheduleType scheduleType,
        BackgroundJobSourceType sourceType,
        string? payloadJson,
        Guid? jobDefinitionId,
        string? correlationId,
        DateTimeOffset scheduledAt,
        CancellationToken ct,
        TimeSpan? delay = null)
    {
        Guid? retryPolicyId = null;
        var maxAttempts = 3;

        if (jobDefinitionId.HasValue)
        {
            var definition = await _dbContext.BackgroundJobDefinitions
                .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId.Value, ct);

            if (definition is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Jobs.DefinitionNotFound", "Background job definition was not found."));
            }

            handlerKey = definition.HandlerKey;
            payloadJson ??= definition.DefaultPayloadJson;
            retryPolicyId = definition.DefaultRetryPolicyId;
            maxAttempts = await ResolveMaxAttemptsAsync(retryPolicyId, ct);
        }
        else if (retryPolicyId.HasValue)
        {
            maxAttempts = await ResolveMaxAttemptsAsync(retryPolicyId, ct);
        }

        var now = _dateTimeProvider.UtcNow;
        var execution = BackgroundJobExecution.Create(
            tenantId,
            handlerKey,
            scheduleType,
            sourceType,
            userId,
            now,
            maxAttempts,
            jobDefinitionId,
            scheduleId: null,
            payloadJson,
            retryPolicyId,
            correlationId,
            scheduledAt);

        _dbContext.BackgroundJobExecutions.Add(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        var externalJobId = delay.HasValue && delay.Value > TimeSpan.Zero
            ? _scheduler.Schedule(() => _executor.ExecuteAsync(execution.Id), delay.Value)
            : _scheduler.Enqueue(() => _executor.ExecuteAsync(execution.Id));

        execution.SetExternalJobId(externalJobId, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(execution.Id);
    }

    private async Task<int> ResolveMaxAttemptsAsync(Guid? retryPolicyId, CancellationToken ct)
    {
        if (!retryPolicyId.HasValue)
        {
            return 3;
        }

        var policy = await _dbContext.BackgroundJobRetryPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == retryPolicyId.Value && p.IsActive, ct);

        return policy?.MaxAttempts ?? 3;
    }

    private async Task<BackgroundJobDefinition?> ResolveDefinitionAsync(
        Guid tenantId,
        Guid? jobDefinitionId,
        string handlerKey,
        CancellationToken ct)
    {
        if (jobDefinitionId.HasValue)
        {
            return await _dbContext.BackgroundJobDefinitions
                .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == jobDefinitionId.Value, ct);
        }

        return await _dbContext.BackgroundJobDefinitions
            .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.HandlerKey == handlerKey && d.IsActive, ct);
    }

    private async Task<List<BackgroundJobWorkflowDelayItemDto>> BuildWorkflowDelayItemsAsync(
        Guid tenantId,
        DateTimeOffset now,
        CancellationToken ct)
    {
        var items = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId
                        && e.HandlerKey == BackgroundJobHandlerKeys.Workflow.DelayedTransition
                        && (e.State == BackgroundJobExecutionState.Pending || e.State == BackgroundJobExecutionState.Queued)
                        && e.ScheduledAt.HasValue)
            .OrderBy(e => e.ScheduledAt)
            .Take(20)
            .ToListAsync(ct);

        return items.Select(e =>
        {
            var payload = ParseWorkflowPayload(e.PayloadJson);
            return new BackgroundJobWorkflowDelayItemDto(
                e.Id,
                payload.WorkflowInstanceId ?? Guid.Empty,
                payload.WorkflowNodeId,
                e.ScheduledAt!.Value,
                e.ScheduledAt.Value - now);
        }).ToList();
    }

    private async Task<List<BackgroundJobSlaViolationItemDto>> BuildSlaViolationItemsAsync(Guid tenantId, CancellationToken ct)
    {
        var items = await _dbContext.BackgroundJobExecutions
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId
                        && e.HandlerKey.StartsWith("sla.")
                        && (e.State == BackgroundJobExecutionState.Failed || e.State == BackgroundJobExecutionState.DeadLettered))
            .OrderByDescending(e => e.CompletedAt)
            .Take(20)
            .Select(e => new BackgroundJobSlaViolationItemDto(
                e.Id,
                e.HandlerKey,
                e.CorrelationId,
                e.CompletedAt ?? e.UpdatedAt,
                e.LastErrorMessage))
            .ToListAsync(ct);

        return items;
    }

    private static IQueryable<BackgroundJobExecution> ApplyExecutionFilter(
        IQueryable<BackgroundJobExecution> query,
        BackgroundJobExecutionSearchFilter filter)
    {
        if (filter.JobDefinitionId.HasValue)
        {
            query = query.Where(e => e.JobDefinitionId == filter.JobDefinitionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.HandlerKey))
        {
            query = query.Where(e => e.HandlerKey == filter.HandlerKey.Trim());
        }

        if (filter.State.HasValue)
        {
            query = query.Where(e => e.State == filter.State.Value);
        }

        if (filter.ScheduleType.HasValue)
        {
            query = query.Where(e => e.ScheduleType == filter.ScheduleType.Value);
        }

        if (filter.SourceType.HasValue)
        {
            query = query.Where(e => e.SourceType == filter.SourceType.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.CorrelationId))
        {
            query = query.Where(e => e.CorrelationId == filter.CorrelationId.Trim());
        }

        if (filter.ScheduledFrom.HasValue)
        {
            query = query.Where(e => e.ScheduledAt >= filter.ScheduledFrom.Value);
        }

        if (filter.ScheduledTo.HasValue)
        {
            query = query.Where(e => e.ScheduledAt <= filter.ScheduledTo.Value);
        }

        if (filter.From.HasValue)
        {
            query = query.Where(e => e.CreatedAt >= filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            query = query.Where(e => e.CreatedAt <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(e =>
                EF.Functions.ILike(e.HandlerKey, $"%{kw}%") ||
                (e.CorrelationId != null && EF.Functions.ILike(e.CorrelationId, $"%{kw}%")) ||
                (e.LastErrorMessage != null && EF.Functions.ILike(e.LastErrorMessage, $"%{kw}%")));
        }

        return query;
    }

    private static IQueryable<BackgroundJobExecution> ApplyMonitoringFilter(
        IQueryable<BackgroundJobExecution> query,
        BackgroundJobMonitoringFilter? filter)
    {
        if (filter is null)
        {
            return query;
        }

        if (!string.IsNullOrWhiteSpace(filter.HandlerKey))
        {
            query = query.Where(e => e.HandlerKey == filter.HandlerKey.Trim());
        }

        if (filter.SourceType.HasValue)
        {
            query = query.Where(e => e.SourceType == filter.SourceType.Value);
        }

        return query;
    }

    private static BackgroundJobDefinitionDetailDto MapDefinitionDetail(BackgroundJobDefinition definition) =>
        new(
            definition.Id,
            definition.Name,
            definition.Code,
            definition.Description,
            definition.HandlerKey,
            definition.DefaultPayloadJson,
            definition.Status,
            definition.DefaultScheduleType,
            definition.DefaultRetryPolicyId,
            definition.IsActive,
            definition.Schedules
                .Where(s => s.IsActive)
                .Select(s => new BackgroundJobScheduleSummaryDto(s.Id, s.ScheduleType, s.NextRunAt, s.IsActive))
                .ToList(),
            definition.CreatedAt,
            definition.UpdatedAt);

    private static BackgroundJobExecutionDetailDto MapExecutionDetail(BackgroundJobExecution execution) =>
        new(
            execution.Id,
            execution.JobDefinitionId,
            execution.HandlerKey,
            execution.PayloadJson,
            execution.State,
            execution.ScheduleType,
            execution.SourceType,
            execution.RetryPolicyId,
            execution.AttemptCount,
            execution.MaxAttempts,
            execution.CorrelationId,
            execution.ExternalJobId,
            execution.LastErrorMessage,
            execution.LastErrorDetailsJson,
            execution.ScheduledAt,
            execution.StartedAt,
            execution.CompletedAt,
            execution.NextRetryAt,
            execution.Attempts
                .OrderBy(a => a.AttemptNumber)
                .Select(a => new BackgroundJobExecutionAttemptDto(
                    a.AttemptNumber,
                    a.State,
                    a.ErrorMessage,
                    a.StartedAt,
                    a.CompletedAt,
                    a.CompletedAt.HasValue ? a.CompletedAt.Value - a.StartedAt : null))
                .ToList(),
            execution.CreatedAt);

    private static readonly System.Linq.Expressions.Expression<Func<BackgroundJobExecution, BackgroundJobExecutionListItemDto>> MapExecutionListItem =
        e => new BackgroundJobExecutionListItemDto(
            e.Id,
            e.JobDefinitionId,
            e.HandlerKey,
            e.State,
            e.ScheduleType,
            e.SourceType,
            e.AttemptCount,
            e.MaxAttempts,
            e.CorrelationId,
            e.ExternalJobId,
            e.LastErrorMessage,
            e.ScheduledAt,
            e.NextRetryAt,
            e.StartedAt,
            e.CompletedAt,
            e.CreatedAt);

    private static BackgroundJobRetryPolicyDto MapRetryPolicy(BackgroundJobRetryPolicy policy) =>
        new(
            policy.Id,
            policy.Name,
            policy.Description,
            policy.MaxAttempts,
            policy.BackoffType,
            policy.InitialDelaySeconds,
            policy.MaxDelaySeconds,
            policy.BackoffMultiplier,
            policy.IsActive);

    private static string SerializeWorkflowPayload(Guid workflowInstanceId, Guid? workflowNodeId, Guid? approvalRequestId) =>
        JsonSerializer.Serialize(new
        {
            WorkflowInstanceId = workflowInstanceId,
            WorkflowNodeId = workflowNodeId,
            ApprovalRequestId = approvalRequestId
        });

    private static WorkflowPayload ParseWorkflowPayload(string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return new WorkflowPayload();
        }

        return JsonSerializer.Deserialize<WorkflowPayload>(payloadJson) ?? new WorkflowPayload();
    }

    private static string IntervalToCron(TimeSpan interval)
    {
        if (interval.TotalMinutes < 1)
        {
            interval = TimeSpan.FromMinutes(1);
        }

        if (interval.TotalHours >= 1 && Math.Abs(interval.TotalMinutes % 60) < 0.01)
        {
            var hours = Math.Max(1, (int)interval.TotalHours);
            return $"0 */{hours} * * *";
        }

        var minutes = Math.Max(1, (int)Math.Round(interval.TotalMinutes));
        return $"*/{minutes} * * * *";
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        userId = _currentUserContext.UserId ?? Guid.Empty;
        return tenantId != Guid.Empty && userId != Guid.Empty;
    }

    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));

    private static Result ManageAccessDenied() =>
        Result.Failure(Error.Forbidden("Jobs.AccessDenied", "You do not have permission to manage background jobs."));

    private static Result<T> AccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Jobs.AccessDenied", "You do not have access to background jobs."));

    private static Result<T> MonitorAccessDenied<T>() =>
        Result.Failure<T>(Error.Forbidden("Jobs.MonitorDenied", "You do not have permission to monitor background jobs."));

    private Task<bool> HasReadAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, JobsReadPermission, JobsManagePermission, JobsMonitorPermission);

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, JobsManagePermission, ct);

    private Task<bool> HasMonitorAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        HasAnyPermissionAsync(userId, tenantId, ct, JobsMonitorPermission, JobsManagePermission);

    private async Task<bool> HasAnyPermissionAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken ct,
        params string[] permissions)
    {
        foreach (var permission in permissions)
        {
            if (await _permissionService.HasPermissionAsync(userId, tenantId, permission, ct))
            {
                return true;
            }
        }

        return false;
    }

    private sealed class WorkflowPayload
    {
        public Guid? WorkflowInstanceId { get; set; }
        public Guid? WorkflowNodeId { get; set; }
        public Guid? ApprovalRequestId { get; set; }
    }
}
