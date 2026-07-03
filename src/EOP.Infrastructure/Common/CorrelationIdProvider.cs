using EOP.BuildingBlocks.Correlation;

namespace EOP.Infrastructure.Common;

internal sealed class CorrelationIdProvider : ICorrelationIdProvider
{
    private Guid _correlationId = Guid.NewGuid();

    public Guid CorrelationId => _correlationId;

    public void SetCorrelationId(Guid correlationId)
    {
        if (correlationId == Guid.Empty)
        {
            throw new ArgumentException("CorrelationId cannot be empty.", nameof(correlationId));
        }

        _correlationId = correlationId;
    }
}
