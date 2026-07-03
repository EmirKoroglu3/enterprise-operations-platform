using System.Text.Json;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Tasks.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.BackgroundJobs.Processors;

internal sealed class SlaBackgroundJobProcessor : IBackgroundJobProcessor
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SlaBackgroundJobProcessor> _logger;

    public SlaBackgroundJobProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<SlaBackgroundJobProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsSlaHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
        var now = dateTimeProvider.UtcNow;

        TenantFilterContext.CurrentTenantId = context.TenantId;

        var payload = ParsePayload(context.PayloadJson);
        var task = await GetTaskAsync(dbContext, payload, cancellationToken);

        switch (context.HandlerKey)
        {
            case BackgroundJobHandlerKeys.Sla.Timer:
                task.EvaluateSla(now, SystemActorId);
                AddActivity(dbContext, task, WorkTaskActivityType.ProgressUpdated, now, "SLA timer background job executed");
                break;
            case BackgroundJobHandlerKeys.Sla.Overdue:
                task.EvaluateSla(now, SystemActorId);
                AddActivity(dbContext, task, WorkTaskActivityType.Updated, now, "SLA overdue background job executed");
                break;
            case BackgroundJobHandlerKeys.Sla.Escalation:
                task.EvaluateSla(now, SystemActorId);
                AddActivity(dbContext, task, WorkTaskActivityType.Updated, now, "SLA escalation background job executed");
                break;
            case BackgroundJobHandlerKeys.Sla.Reminder:
                task.ApplySlaPolicy(task.SlaPolicyId, payload.ReminderAt ?? now, SystemActorId, now);
                AddActivity(dbContext, task, WorkTaskActivityType.Updated, now, "SLA reminder background job executed");
                break;
            default:
                throw new InvalidOperationException($"Unsupported SLA handler key: {context.HandlerKey}");
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Processed SLA background job {HandlerKey} for execution {ExecutionId}",
            context.HandlerKey,
            context.ExecutionId);
    }

    private static async Task<WorkTask> GetTaskAsync(
        ApplicationDbContext dbContext,
        SlaJobPayload payload,
        CancellationToken ct)
    {
        if (!payload.TaskId.HasValue)
        {
            throw new InvalidOperationException("TaskId is required for SLA jobs.");
        }

        return await dbContext.WorkTasks
            .FirstOrDefaultAsync(t => t.Id == payload.TaskId.Value, ct)
            ?? throw new InvalidOperationException("Task was not found for SLA job.");
    }

    private static void AddActivity(
        ApplicationDbContext dbContext,
        WorkTask task,
        WorkTaskActivityType activityType,
        DateTimeOffset occurredAt,
        string message)
    {
        dbContext.WorkTaskActivityEvents.Add(
            WorkTaskActivityEvent.Create(
                task.Id,
                task.TenantId,
                activityType,
                SystemActorId,
                occurredAt,
                message));
    }

    private static SlaJobPayload ParsePayload(string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return new SlaJobPayload();
        }

        return JsonSerializer.Deserialize<SlaJobPayload>(payloadJson) ?? new SlaJobPayload();
    }

    private sealed class SlaJobPayload
    {
        public Guid? TaskId { get; set; }
        public DateTimeOffset? ReminderAt { get; set; }
    }
}
