namespace Elysium.Resources.Contracts.Events;

public sealed class ResourceAllocationRequestedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public Guid ResourceItemId { get; init; }

    public Guid InventoryLocationId { get; init; }

    public decimal Quantity { get; init; }

    public Guid RequestedByUserId { get; init; }
}