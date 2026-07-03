using MediatR;

namespace EOP.SharedKernel.Events;

public interface IDomainEvent : INotification
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }

    Guid? TenantId { get; }

    Guid? CorrelationId { get; }
}
