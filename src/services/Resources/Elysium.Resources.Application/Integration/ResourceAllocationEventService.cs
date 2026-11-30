using System.Text.Json;
using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Application.Common;
using Elysium.Resources.Application.Workflow;
using Elysium.Resources.Contracts.Events;
using Elysium.Resources.Domain.Integration;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Application.Integration;

public sealed class ResourceAllocationEventService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IResourcesDbContext _db;
    private readonly ReservationWorkflowService _workflow;

    public ResourceAllocationEventService(
        IResourcesDbContext db,
        ReservationWorkflowService workflow)
    {
        _db = db;
        _workflow = workflow;
    }

    public async Task ProcessResourceAllocationRequestedAsync(
        IntegrationEventEnvelope<ResourceAllocationRequestedPayload> envelope,
        CancellationToken cancellationToken = default)
    {
        if (envelope.EventType != "ResourceAllocationRequested")
        {
            await WriteFailureOutboxAsync(
                envelope,
                "Unsupported event type.",
                null,
                cancellationToken);
            return;
        }

        if (envelope.EventVersion != 1)
        {
            await WriteFailureOutboxAsync(
                envelope,
                "Unsupported event version.",
                null,
                cancellationToken);
            return;
        }

        var existing = await _db.ProcessedInboxMessages
            .AnyAsync(m => m.MessageId == envelope.MessageId, cancellationToken);

        if (existing)
        {
            return;
        }

        _db.ProcessedInboxMessages.Add(
            new ProcessedInboxMessage(envelope.MessageId, envelope.EventType));

        try
        {
            var reservation = await _workflow.CreateReservationAsync(
                new CreateReservationRequest(
                    envelope.Payload.ResourceItemId,
                    envelope.Payload.InventoryLocationId,
                    envelope.Payload.AssistanceRequestId,
                    envelope.Payload.Quantity,
                    null),
                cancellationToken);

            await _workflow.ConfirmReservationAsync(reservation.Id, cancellationToken);

            var allocation = await _workflow.CreateAllocationAsync(
                new CreateAllocationRequest(reservation.Id, envelope.Payload.Quantity),
                envelope.Payload.RequestedByUserId,
                cancellationToken);

            await _workflow.ApproveAllocationAsync(allocation.Id, cancellationToken);

            var successPayload = new ResourceAllocatedPayload
            {
                AssistanceRequestId = envelope.Payload.AssistanceRequestId,
                ResourceItemId = envelope.Payload.ResourceItemId,
                ReservationId = reservation.Id,
                AllocationId = allocation.Id,
                Quantity = envelope.Payload.Quantity,
                Succeeded = true
            };

            _db.IntegrationOutboxMessages.Add(
                CreateOutboxMessage(
                    envelope,
                    "ResourceAllocated",
                    successPayload));

            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (Exceptions.ResourceServiceException ex)
        {
            var shortageId = await _db.Shortages
                .AsNoTracking()
                .Where(s => s.AssistanceRequestId == envelope.Payload.AssistanceRequestId)
                .OrderByDescending(s => s.DetectedAtUtc)
                .Select(s => (Guid?)s.Id)
                .FirstOrDefaultAsync(cancellationToken);

            await WriteFailureOutboxAsync(
                envelope,
                ex.Message,
                shortageId,
                cancellationToken);
        }
    }

    private async Task WriteFailureOutboxAsync(
        IntegrationEventEnvelope<ResourceAllocationRequestedPayload> envelope,
        string reason,
        Guid? shortageId,
        CancellationToken cancellationToken)
    {
        var failurePayload = new ResourceAllocatedPayload
        {
            AssistanceRequestId = envelope.Payload.AssistanceRequestId,
            ResourceItemId = envelope.Payload.ResourceItemId,
            Quantity = envelope.Payload.Quantity,
            Succeeded = false,
            FailureReason = reason,
            ShortageId = shortageId
        };

        _db.IntegrationOutboxMessages.Add(
            CreateOutboxMessage(envelope, "ResourceAllocated", failurePayload));

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static IntegrationOutboxMessage CreateOutboxMessage<TPayload>(
        IntegrationEventEnvelope<ResourceAllocationRequestedPayload> source,
        string eventType,
        TPayload payload)
    {
        var messageId = Guid.NewGuid();
        var json = JsonSerializer.Serialize(payload, JsonOptions);

        return new IntegrationOutboxMessage(
            messageId,
            eventType,
            1,
            json,
            source.CorrelationId,
            source.MessageId,
            "ResourcesService");
    }
}