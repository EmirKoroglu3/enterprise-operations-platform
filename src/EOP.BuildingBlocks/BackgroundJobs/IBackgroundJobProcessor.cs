namespace EOP.BuildingBlocks.BackgroundJobs;

public sealed record BackgroundJobProcessorContext(
    Guid ExecutionId,
    Guid TenantId,
    string HandlerKey,
    string? PayloadJson,
    string? CorrelationId,
    int AttemptNumber);

public interface IBackgroundJobProcessor
{
    bool CanHandle(string handlerKey);

    Task ProcessAsync(BackgroundJobProcessorContext context, CancellationToken cancellationToken = default);
}
