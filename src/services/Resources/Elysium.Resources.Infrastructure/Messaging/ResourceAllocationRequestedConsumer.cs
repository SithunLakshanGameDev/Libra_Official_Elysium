using Elysium.Resources.Application.Integration;
using Elysium.Resources.Contracts.Events;
using MassTransit;

namespace Elysium.Resources.Infrastructure.Messaging;

public sealed class ResourceAllocationRequestedConsumer
    : IConsumer<IntegrationEventEnvelope<ResourceAllocationRequestedPayload>>
{
    private readonly ResourceAllocationEventService _eventService;

    public ResourceAllocationRequestedConsumer(ResourceAllocationEventService eventService)
    {
        _eventService = eventService;
    }

    public Task Consume(ConsumeContext<IntegrationEventEnvelope<ResourceAllocationRequestedPayload>> context)
    {
        return _eventService.ProcessResourceAllocationRequestedAsync(
            context.Message,
            context.CancellationToken);
    }
}