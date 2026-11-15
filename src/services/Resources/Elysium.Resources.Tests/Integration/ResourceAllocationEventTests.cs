using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Application.Integration;
using Elysium.Resources.Application.Workflow;
using Elysium.Resources.Contracts.Events;
using Elysium.Resources.Domain.StockTransactions;
using Elysium.Resources.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Tests.Integration;

public sealed class ResourceAllocationEventTests
{
    [Fact]
    public async Task DuplicateMessageId_ProcessesAllocationOnce()
    {
        await using var factory = await SqliteResourcesContextFactory.CreateAsync();
        var inventory = new InventoryService(factory.AsInterface());
        var workflow = new ReservationWorkflowService(factory.AsInterface());
        var eventService = new ResourceAllocationEventService(factory.AsInterface(), workflow);
        var actor = Guid.NewGuid();

        var item = await inventory.CreateResourceItemAsync(
            new CreateResourceItemRequest("blk", "Blankets", "each", "Warm"));
        var location = await inventory.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest("ST", "Store", null, null));

        await inventory.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                5,
                "IN",
                "Stock in"),
            actor);

        var messageId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();
        var assistanceRequestId = Guid.NewGuid();

        var envelope = new IntegrationEventEnvelope<ResourceAllocationRequestedPayload>
        {
            MessageId = messageId,
            EventType = "ResourceAllocationRequested",
            EventVersion = 1,
            OccurredAtUtc = DateTime.UtcNow,
            CorrelationId = correlationId,
            Producer = "AssistanceService",
            Payload = new ResourceAllocationRequestedPayload
            {
                AssistanceRequestId = assistanceRequestId,
                ResourceItemId = item.Id,
                InventoryLocationId = location.Id,
                Quantity = 2,
                RequestedByUserId = actor
            }
        };

        await eventService.ProcessResourceAllocationRequestedAsync(envelope);
        await eventService.ProcessResourceAllocationRequestedAsync(envelope);

        var reservationCount = await factory.Context.Reservations.CountAsync();
        var outboxCount = await factory.Context.IntegrationOutboxMessages.CountAsync();
        var inboxCount = await factory.Context.ProcessedInboxMessages.CountAsync();

        Assert.Equal(1, reservationCount);
        Assert.Equal(1, inboxCount);
        Assert.Equal(1, outboxCount);

        var outbox = await factory.Context.IntegrationOutboxMessages.SingleAsync();
        Assert.Equal(correlationId, outbox.CorrelationId);
    }
}