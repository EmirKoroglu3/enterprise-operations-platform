namespace EOP.SharedKernel.Events;

public abstract record IntegrationEvent : DomainEvent
{
    protected IntegrationEvent(Guid? tenantId = null, Guid? correlationId = null)
        : base(tenantId, correlationId)
    {
    }
}
