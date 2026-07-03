using EOP.SharedKernel.Events;

namespace EOP.BuildingBlocks.Messaging;

public interface IEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);

    Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
