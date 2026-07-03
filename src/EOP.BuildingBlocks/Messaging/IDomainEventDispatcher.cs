using EOP.SharedKernel.Events;

namespace EOP.BuildingBlocks.Messaging;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
