using System.Text.Json;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.BackgroundJobs.Entities;
using EOP.Domain.BackgroundJobs.Enums;
using EOP.Infrastructure.BackgroundJobs;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Microsoft;

internal sealed class MicrosoftBackgroundJobDispatcher
{
    private static readonly Guid SystemActorId = Guid.Empty;

    private readonly ApplicationDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobScheduler _scheduler;
    private readonly BackgroundJobExecutor _executor;
    private readonly IDateTimeProvider _dateTimeProvider;

    public MicrosoftBackgroundJobDispatcher(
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

    public async Task<Guid> EnqueueSyncJobAsync(Guid tenantId, Guid syncJobId, Guid createdById, CancellationToken ct)
    {
        var now = _dateTimeProvider.UtcNow;
        var execution = BackgroundJobExecution.Create(
            tenantId,
            BackgroundJobHandlerKeys.Microsoft.Sync,
            BackgroundJobScheduleType.OneTime,
            BackgroundJobSourceType.System,
            createdById,
            now,
            maxAttempts: 3,
            payloadJson: JsonSerializer.Serialize(new { syncJobId }));

        _dbContext.BackgroundJobExecutions.Add(execution);
        await _unitOfWork.SaveChangesAsync(ct);

        var externalId = _scheduler.Enqueue(() => _executor.ExecuteAsync(execution.Id));
        execution.SetExternalJobId(externalId, createdById, now);
        await _uowSave(ct);
        return execution.Id;
    }

    public async Task EnqueueMailJobAsync(Guid tenantId, Guid mailQueueItemId, Guid createdById, CancellationToken ct)
    {
        var now = _dateTimeProvider.UtcNow;
        var execution = BackgroundJobExecution.Create(
            tenantId,
            BackgroundJobHandlerKeys.Microsoft.MailDelivery,
            BackgroundJobScheduleType.OneTime,
            BackgroundJobSourceType.System,
            createdById,
            now,
            maxAttempts: 5,
            payloadJson: JsonSerializer.Serialize(new { mailQueueItemId }));

        _dbContext.BackgroundJobExecutions.Add(execution);
        await _unitOfWork.SaveChangesAsync(ct);
        _scheduler.Enqueue(() => _executor.ExecuteAsync(execution.Id));
    }

    private Task _uowSave(CancellationToken ct) => _unitOfWork.SaveChangesAsync(ct);
}
