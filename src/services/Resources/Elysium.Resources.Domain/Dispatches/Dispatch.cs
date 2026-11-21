namespace Elysium.Resources.Domain.Dispatches;

public sealed class Dispatch
{
    private Dispatch()
    {
    }

    public Dispatch(
        Guid allocationId,
        Guid inventoryLocationId,
        decimal quantity,
        string destinationDescription,
        Guid dispatchedByUserId)
    {
        if (allocationId == Guid.Empty)
        {
            throw new ArgumentException("Allocation ID is required.", nameof(allocationId));
        }

        if (inventoryLocationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Inventory location ID is required.",
                nameof(inventoryLocationId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Dispatched quantity must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(destinationDescription))
        {
            throw new ArgumentException(
                "Destination description is required.",
                nameof(destinationDescription));
        }

        if (dispatchedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Dispatcher user ID is required.",
                nameof(dispatchedByUserId));
        }

        Id = Guid.NewGuid();
        AllocationId = allocationId;
        InventoryLocationId = inventoryLocationId;
        Quantity = quantity;
        DestinationDescription = destinationDescription.Trim();
        Status = DispatchStatus.Scheduled;
        DispatchedByUserId = dispatchedByUserId;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
        RowVersion = new byte[8];
    }

    public Guid Id { get; private set; }

    public Guid AllocationId { get; private set; }

    public Guid InventoryLocationId { get; private set; }

    public decimal Quantity { get; private set; }

    public string DestinationDescription { get; private set; } = string.Empty;

    public DispatchStatus Status { get; private set; }

    public Guid DispatchedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}
