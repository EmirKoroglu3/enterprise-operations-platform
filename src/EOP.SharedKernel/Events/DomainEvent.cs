namespace EOP.SharedKernel.Events;

public abstract record DomainEvent : IDomainEvent
{
    protected DomainEvent(Guid? tenantId = null, Guid? correlationId = null)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTimeOffset.UtcNow;
        TenantId = tenantId;
        CorrelationId = correlationId;
    }

    public Guid EventId { get; init; }

    public DateTimeOffset OccurredOn { get; init; }

    public Guid? TenantId { get; init; }

    public Guid? CorrelationId { get; init; }
}
