using EOP.BuildingBlocks.Messaging;
using EOP.SharedKernel.Events;

namespace EOP.Persistence.Migrations;

internal sealed class DesignTimeDomainEventDispatcher : IDomainEventDispatcher
{
    public Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
