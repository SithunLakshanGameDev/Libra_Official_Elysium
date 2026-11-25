using Elysium.Intelligence.Domain.Integration;

namespace Elysium.Intelligence.Application.Integration;

public sealed class OutboxDispatchService
{
    private readonly IIntegrationEventStore _store;
    private readonly IIntegrationEventPublisher _publisher;

    public OutboxDispatchService(IIntegrationEventStore store, IIntegrationEventPublisher publisher)
    {
        _store = store;
        _publisher = publisher;
    }

    public async Task PublishPendingAsync(CancellationToken cancellationToken)
    {
        var pending = await _store.ListPendingAsync(cancellationToken);
        foreach (var message in pending)
        {
            try
            {
                await _publisher.PublishAsync(
                    message.MessageId,
                    message.EventType,
                    message.EventVersion,
                    message.PayloadJson,
                    message.CorrelationId,
                    message.Producer,
                    message.OccurredAtUtc,
                    cancellationToken);
                message.MarkPublished(DateTime.UtcNow);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.RecordFailure(exception.Message);
            }
        }

        if (pending.Count > 0)
        {
            await _store.SaveAsync(cancellationToken);
        }
    }
}
