using System.Text.Json;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.BackgroundJobs.Processors;

internal sealed class WorkflowBackgroundJobProcessor : IBackgroundJobProcessor
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WorkflowBackgroundJobProcessor> _logger;

    public WorkflowBackgroundJobProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<WorkflowBackgroundJobProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public bool CanHandle(string handlerKey) => BackgroundJobHandlerKeys.IsWorkflowHandler(handlerKey);

    public async Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
        var now = dateTimeProvider.UtcNow;

        TenantFilterContext.CurrentTenantId = context.TenantId;

        var payload = ParsePayload(context.PayloadJson);

        switch (context.HandlerKey)
        {
            case BackgroundJobHandlerKeys.Workflow.Timeout:
                await ProcessTimeoutAsync(dbContext, payload, now, cancellationToken);
                break;
            case BackgroundJobHandlerKeys.Workflow.Reminder:
                await ProcessReminderAsync(dbContext, payload, now, cancellationToken);
                break;
            case BackgroundJobHandlerKeys.Workflow.Escalation:
                await ProcessEscalationAsync(dbContext, payload, now, cancellationToken);
                break;
            case BackgroundJobHandlerKeys.Workflow.AutoApprove:
                await ProcessAutoApproveAsync(dbContext, payload, now, cancellationToken);
                break;
            case BackgroundJobHandlerKeys.Workflow.AutoReject:
                await ProcessAutoRejectAsync(dbContext, payload, now, cancellationToken);
                break;
            case BackgroundJobHandlerKeys.Workflow.DelayedTransition:
                await ProcessDelayedTransitionAsync(dbContext, payload, now, cancellationToken);
                break;
            default:
                throw new InvalidOperationException($"Unsupported workflow handler key: {context.HandlerKey}");
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Processed workflow background job {HandlerKey} for execution {ExecutionId}",
            context.HandlerKey,
            context.ExecutionId);
    }

    private static async Task ProcessTimeoutAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.WorkflowInstanceId.HasValue)
        {
            throw new InvalidOperationException("WorkflowInstanceId is required for timeout jobs.");
        }

        var instance = await dbContext.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == payload.WorkflowInstanceId.Value, ct)
            ?? throw new InvalidOperationException("Workflow instance was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                instance.TenantId,
                instance.Id,
                WorkflowEventType.Timeout,
                SystemActorId,
                now,
                $"Background timeout job executed for approval request {payload.ApprovalRequestId}"));
    }

    private static async Task ProcessReminderAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.WorkflowInstanceId.HasValue)
        {
            throw new InvalidOperationException("WorkflowInstanceId is required for reminder jobs.");
        }

        var instance = await dbContext.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == payload.WorkflowInstanceId.Value, ct)
            ?? throw new InvalidOperationException("Workflow instance was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                instance.TenantId,
                instance.Id,
                WorkflowEventType.ReminderSent,
                SystemActorId,
                now,
                $"Background reminder job executed for approval request {payload.ApprovalRequestId}"));
    }

    private static async Task ProcessEscalationAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.WorkflowInstanceId.HasValue)
        {
            throw new InvalidOperationException("WorkflowInstanceId is required for escalation jobs.");
        }

        var instance = await dbContext.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == payload.WorkflowInstanceId.Value, ct)
            ?? throw new InvalidOperationException("Workflow instance was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                instance.TenantId,
                instance.Id,
                WorkflowEventType.Escalated,
                SystemActorId,
                now,
                $"Background escalation job executed for approval request {payload.ApprovalRequestId}"));
    }

    private static async Task ProcessAutoApproveAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.ApprovalRequestId.HasValue)
        {
            throw new InvalidOperationException("ApprovalRequestId is required for auto-approve jobs.");
        }

        var approval = await dbContext.WorkflowApprovalRequests
            .FirstOrDefaultAsync(r => r.Id == payload.ApprovalRequestId.Value, ct)
            ?? throw new InvalidOperationException("Workflow approval request was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                approval.TenantId,
                approval.WorkflowInstanceId,
                WorkflowEventType.AutoApproval,
                SystemActorId,
                now,
                "Background auto-approve job executed"));
    }

    private static async Task ProcessAutoRejectAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.ApprovalRequestId.HasValue)
        {
            throw new InvalidOperationException("ApprovalRequestId is required for auto-reject jobs.");
        }

        var approval = await dbContext.WorkflowApprovalRequests
            .FirstOrDefaultAsync(r => r.Id == payload.ApprovalRequestId.Value, ct)
            ?? throw new InvalidOperationException("Workflow approval request was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                approval.TenantId,
                approval.WorkflowInstanceId,
                WorkflowEventType.AutoReject,
                SystemActorId,
                now,
                "Background auto-reject job executed"));
    }

    private static async Task ProcessDelayedTransitionAsync(
        ApplicationDbContext dbContext,
        WorkflowJobPayload payload,
        DateTimeOffset now,
        CancellationToken ct)
    {
        if (!payload.WorkflowInstanceId.HasValue)
        {
            throw new InvalidOperationException("WorkflowInstanceId is required for delayed transition jobs.");
        }

        var instance = await dbContext.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == payload.WorkflowInstanceId.Value, ct)
            ?? throw new InvalidOperationException("Workflow instance was not found.");

        dbContext.WorkflowExecutionEvents.Add(
            WorkflowExecutionEvent.Create(
                instance.TenantId,
                instance.Id,
                WorkflowEventType.StepExited,
                SystemActorId,
                now,
                $"Background delayed transition executed for node {payload.WorkflowNodeId}"));
    }

    private static WorkflowJobPayload ParsePayload(string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return new WorkflowJobPayload();
        }

        return JsonSerializer.Deserialize<WorkflowJobPayload>(payloadJson) ?? new WorkflowJobPayload();
    }

    private sealed class WorkflowJobPayload
    {
        public Guid? WorkflowInstanceId { get; set; }
        public Guid? WorkflowNodeId { get; set; }
        public Guid? ApprovalRequestId { get; set; }
    }
}
