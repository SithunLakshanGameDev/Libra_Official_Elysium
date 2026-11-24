using Elysium.Operations.Application.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Elysium.Operations.Infrastructure.Messaging;

public class MassTransitEventPublisher(IPublishEndpoint publish) : IEventPublisher
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class =>
        publish.Publish(message, ct);
}

/// <summary>Used when RabbitMQ is not configured (local dev / tests): just logs the event.</summary>
public class LoggingEventPublisher(ILogger<LoggingEventPublisher> logger) : IEventPublisher
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        logger.LogInformation("RabbitMQ not configured - event {EventType} not sent: {Event}", typeof(T).Name, message);
        return Task.CompletedTask;
    }
}
