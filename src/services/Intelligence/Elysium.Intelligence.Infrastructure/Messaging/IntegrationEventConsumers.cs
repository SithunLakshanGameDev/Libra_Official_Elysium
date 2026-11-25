using Elysium.Intelligence.Application.Integration;
using MassTransit;

namespace Elysium.Intelligence.Infrastructure.Messaging;

public sealed class PublishedOutboxConsumer : IConsumer<PublishedOutboxMessage>
{
    private readonly IntegrationEventDispatcher _dispatcher;

    public PublishedOutboxConsumer(IntegrationEventDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public Task Consume(ConsumeContext<PublishedOutboxMessage> context)
    {
        var message = context.Message;
        var json = IntegrationEventSerializer.Serialize(new
        {
            eventId = message.EventId,
            eventType = message.EventType,
            eventVersion = message.EventVersion,
            payloadJson = message.PayloadJson,
            correlationId = message.CorrelationId,
            producer = message.Producer,
            occurredAtUtc = message.OccurredAtUtc
        });
        return _dispatcher.DispatchAsync(json, context.CancellationToken);
    }
}

public sealed class VolunteerAssignedConsumer : IConsumer<VolunteerAssignedEvent>
{
    private readonly IntegrationEventDispatcher _dispatcher;

    public VolunteerAssignedConsumer(IntegrationEventDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public Task Consume(ConsumeContext<VolunteerAssignedEvent> context)
    {
        var message = context.Message;
        return _dispatcher.DispatchVolunteerAsync(
            message.EventId,
            message.AssignmentId,
            message.TaskId,
            message.VolunteerId,
            context.CancellationToken);
    }
}

public sealed class RabbitIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public RabbitIntegrationEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublishAsync(
        Guid messageId,
        string eventType,
        int eventVersion,
        string payloadJson,
        string correlationId,
        string producer,
        DateTime occurredAtUtc,
        CancellationToken cancellationToken)
    {
        return _publishEndpoint.Publish(
            new PublishedOutboxMessage(
                messageId,
                eventType,
                eventVersion,
                payloadJson,
                correlationId,
                producer,
                occurredAtUtc),
            cancellationToken);
    }
}
