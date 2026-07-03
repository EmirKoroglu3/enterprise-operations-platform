namespace EOP.BuildingBlocks.Correlation;

public interface ICorrelationIdProvider
{
    Guid CorrelationId { get; }

    void SetCorrelationId(Guid correlationId);
}
