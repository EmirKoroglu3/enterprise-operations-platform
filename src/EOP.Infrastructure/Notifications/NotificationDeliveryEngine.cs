using System.Text.Json;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Notifications;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.Domain.Notifications.Entities;
using EOP.Domain.Notifications.Enums;
using EOP.Infrastructure.BackgroundJobs;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Notifications;

internal sealed class NotificationDeliveryEngine
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly ApplicationDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly BackgroundJobExecutor _executor;
    private readonly IDateTimeProvider _dateTimeProvider;

    public NotificationDeliveryEngine(
        ApplicationDbContext dbContext,
        IUnitOfWork unitOfWork,
        IBackgroundJobScheduler scheduler,
        BackgroundJobExecutor executor,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _scheduler = scheduler;
        _executor = executor;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Guid> ScheduleDeliveryAsync(
        NotificationDelivery delivery,
        string? correlationId,
        CancellationToken ct)
    {
        var handlerKey = ToHandlerKey(delivery.Channel);
        var payloadJson = BuildPayload(delivery.Id);
        var now = _dateTimeProvider.UtcNow;
        var scheduledAt = delivery.ScheduledAt ?? now;
        var delay = scheduledAt > now ? scheduledAt - now : (TimeSpan?)null;

        var execution = BackgroundJobExecution.Create(
            delivery.TenantId,
            handlerKey,
            BackgroundJobScheduleType.OneTime,
            BackgroundJobSourceType.System,
            SystemActorId,
            now,
            maxAttempts: delivery.MaxAttempts,
            jobDefinitionId: null,
            scheduleId: null,
            payloadJson,
            retryPolicyId: null,
            correlationId ?? delivery.NotificationId.ToString(),
            scheduledAt);

        _dbContext.BackgroundJobExecutions.Add(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        var externalJobId = delay.HasValue && delay.Value > TimeSpan.Zero
            ? _scheduler.Schedule(() => _executor.ExecuteAsync(execution.Id), delay.Value)
            : _scheduler.Enqueue(() => _executor.ExecuteAsync(execution.Id));

        execution.SetExternalJobId(externalJobId, SystemActorId, now);
        delivery.SetBackgroundJobExecutionId(execution.Id, SystemActorId, now);
        await _unitOfWork.SaveChangesAsync(ct);

        return execution.Id;
    }

    public static string BuildPayload(Guid deliveryId) =>
        JsonSerializer.Serialize(new { deliveryId });

    public static Guid? TryParseDeliveryId(string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(payloadJson);
            if (document.RootElement.TryGetProperty("deliveryId", out var element)
                && element.TryGetGuid(out var deliveryId))
            {
                return deliveryId;
            }
        }
        catch (JsonException)
        {
            return null;
        }

        return null;
    }

    public static string ToHandlerKey(NotificationChannelType channel)
    {
        var buildingBlockChannel = channel switch
        {
            NotificationChannelType.InApp => NotificationChannel.InApp,
            NotificationChannelType.Email => NotificationChannel.Email,
            NotificationChannelType.SignalR => NotificationChannel.SignalR,
            NotificationChannelType.Teams => NotificationChannel.Teams,
            NotificationChannelType.Sms => NotificationChannel.Sms,
            NotificationChannelType.Push => NotificationChannel.Push,
            NotificationChannelType.Webhook => NotificationChannel.Webhook,
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, null)
        };

        return NotificationChannelMapper.ToHandlerKey(buildingBlockChannel);
    }
}
