using System.Text.Json;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.BackgroundJobs;

public sealed class BackgroundJobExecutor
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly ILogger<BackgroundJobExecutor> _logger;

    public BackgroundJobExecutor(
        IServiceScopeFactory scopeFactory,
        IBackgroundJobScheduler scheduler,
        ILogger<BackgroundJobExecutor> logger)
    {
        _scopeFactory = scopeFactory;
        _scheduler = scheduler;
        _logger = logger;
    }

    public Task ExecuteAsync(Guid executionId) =>
        ExecuteInternalAsync(executionId, CancellationToken.None);

    public Task ExecuteScheduledAsync(Guid scheduleId) =>
        ExecuteScheduledInternalAsync(scheduleId, CancellationToken.None);

    private async Task ExecuteInternalAsync(Guid executionId, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var processors = scope.ServiceProvider.GetServices<IBackgroundJobProcessor>().ToList();
        var now = dateTimeProvider.UtcNow;

        var execution = await dbContext.BackgroundJobExecutions
            .Include(e => e.Attempts)
            .FirstOrDefaultAsync(e => e.Id == executionId, cancellationToken);

        if (execution is null)
        {
            _logger.LogWarning("Background job execution {ExecutionId} was not found.", executionId);
            return;
        }

        if (execution.State is BackgroundJobExecutionState.Cancelled
            or BackgroundJobExecutionState.Succeeded
            or BackgroundJobExecutionState.DeadLettered)
        {
            return;
        }

        TenantFilterContext.CurrentTenantId = execution.TenantId;

        execution.BeginAttempt(now, SystemActorId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var processor = processors.FirstOrDefault(p => p.CanHandle(execution.HandlerKey));
        if (processor is null)
        {
            await HandleFailureAsync(
                dbContext,
                unitOfWork,
                execution,
                now,
                $"No processor registered for handler key '{execution.HandlerKey}'.",
                null,
                cancellationToken);
            return;
        }

        try
        {
            var context = new BackgroundJobProcessorContext(
                execution.Id,
                execution.TenantId,
                execution.HandlerKey,
                execution.PayloadJson,
                execution.CorrelationId,
                execution.AttemptCount);

            await processor.ProcessAsync(context, cancellationToken);

            execution.MarkSucceeded(now, SystemActorId);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Background job execution {ExecutionId} failed on attempt {Attempt}", executionId, execution.AttemptCount);
            await HandleFailureAsync(
                dbContext,
                unitOfWork,
                execution,
                now,
                ex.Message,
                JsonSerializer.Serialize(new { ex.GetType().Name, ex.StackTrace }),
                cancellationToken);
        }
    }

    private async Task ExecuteScheduledInternalAsync(Guid scheduleId, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var now = dateTimeProvider.UtcNow;

        var schedule = await dbContext.BackgroundJobSchedules
            .FirstOrDefaultAsync(s => s.Id == scheduleId && s.IsActive, cancellationToken);

        if (schedule is null)
        {
            return;
        }

        TenantFilterContext.CurrentTenantId = schedule.TenantId;

        var definition = schedule.JobDefinitionId != Guid.Empty
            ? await dbContext.BackgroundJobDefinitions.FirstOrDefaultAsync(d => d.Id == schedule.JobDefinitionId, cancellationToken)
            : null;

        var handlerKey = definition?.HandlerKey
            ?? throw new InvalidOperationException("Scheduled job requires an active definition with handler key.");

        var maxAttempts = await ResolveMaxAttemptsAsync(dbContext, definition?.DefaultRetryPolicyId, cancellationToken);

        var execution = BackgroundJobExecution.Create(
            schedule.TenantId,
            handlerKey,
            schedule.ScheduleType,
            BackgroundJobSourceType.Scheduled,
            SystemActorId,
            now,
            maxAttempts,
            definition?.Id,
            schedule.Id,
            schedule.PayloadJson ?? definition?.DefaultPayloadJson,
            definition?.DefaultRetryPolicyId,
            correlationId: $"schedule:{schedule.Id}",
            scheduledAt: now);

        dbContext.BackgroundJobExecutions.Add(execution);

        if (schedule.ScheduleType == BackgroundJobScheduleType.Recurring && schedule.Interval.HasValue)
        {
            schedule.UpdateNextRunAt(now.Add(schedule.Interval.Value), SystemActorId, now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var externalJobId = _scheduler.Enqueue(() => ExecuteAsync(execution.Id));
        execution.SetExternalJobId(externalJobId, SystemActorId, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task HandleFailureAsync(
        ApplicationDbContext dbContext,
        IUnitOfWork unitOfWork,
        BackgroundJobExecution execution,
        DateTimeOffset now,
        string errorMessage,
        string? errorDetailsJson,
        CancellationToken cancellationToken)
    {
        if (execution.CanRetry())
        {
            var retryPolicy = await ResolveRetryPolicyAsync(dbContext, execution.RetryPolicyId, cancellationToken);
            var delay = retryPolicy?.CalculateRetryDelay(execution.AttemptCount) ?? TimeSpan.FromSeconds(30);
            var nextRetryAt = now.Add(delay);

            execution.MarkFailed(errorMessage, errorDetailsJson, now, SystemActorId, nextRetryAt, willRetry: true);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var externalJobId = _scheduler.Schedule(() => ExecuteAsync(execution.Id), delay);
            execution.SetExternalJobId(externalJobId, SystemActorId, now);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        execution.MarkFailed(errorMessage, errorDetailsJson, now, SystemActorId, null, willRetry: false);
        execution.MarkDeadLettered(now, SystemActorId);

        var deadLetter = BackgroundJobDeadLetterItem.Create(
            execution.TenantId,
            execution.Id,
            execution.HandlerKey,
            execution.PayloadJson,
            execution.CorrelationId,
            errorMessage,
            errorDetailsJson,
            execution.AttemptCount,
            now,
            execution.ScheduledAt ?? execution.CreatedAt,
            SystemActorId);

        dbContext.BackgroundJobDeadLetterItems.Add(deadLetter);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static async Task<int> ResolveMaxAttemptsAsync(
        ApplicationDbContext dbContext,
        Guid? retryPolicyId,
        CancellationToken ct)
    {
        var policy = await ResolveRetryPolicyAsync(dbContext, retryPolicyId, ct);
        return policy?.MaxAttempts ?? 3;
    }

    private static async Task<BackgroundJobRetryPolicy?> ResolveRetryPolicyAsync(
        ApplicationDbContext dbContext,
        Guid? retryPolicyId,
        CancellationToken ct)
    {
        if (!retryPolicyId.HasValue)
        {
            return null;
        }

        return await dbContext.BackgroundJobRetryPolicies
            .FirstOrDefaultAsync(p => p.Id == retryPolicyId.Value && p.IsActive, ct);
    }
}
