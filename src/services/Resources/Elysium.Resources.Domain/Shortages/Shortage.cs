namespace Elysium.Resources.Domain.Shortages;

public sealed class Shortage
{
    private Shortage()
    {
    }

    public Shortage(
        Guid resourceItemId,
        Guid? inventoryLocationId,
        Guid assistanceRequestId,
        decimal requestedQuantity,
        decimal availableQuantity,
        string? notes = null)
    {
        if (resourceItemId == Guid.Empty)
        {
            throw new ArgumentException("Resource item ID is required.", nameof(resourceItemId));
        }

        if (inventoryLocationId is Guid locationId && locationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Inventory location ID cannot be empty when provided.",
                nameof(inventoryLocationId));
        }

        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (requestedQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requestedQuantity),
                "Requested quantity must be greater than zero.");
        }

        if (availableQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(availableQuantity),
                "Available quantity cannot be negative.");
        }

        if (requestedQuantity <= availableQuantity)
        {
            throw new ArgumentException(
                "Shortage requires requested quantity to exceed available quantity.");
        }

        Id = Guid.NewGuid();
        ResourceItemId = resourceItemId;
        InventoryLocationId = inventoryLocationId;
        AssistanceRequestId = assistanceRequestId;
        RequestedQuantity = requestedQuantity;
        AvailableQuantity = availableQuantity;
        Notes = notes?.Trim();
        Status = ShortageStatus.Open;
        DetectedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DetectedAtUtc;
        RowVersion = new byte[8];
    }

    public Guid Id { get; private set; }

    public Guid ResourceItemId { get; private set; }

    public Guid? InventoryLocationId { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public decimal RequestedQuantity { get; private set; }

    public decimal AvailableQuantity { get; private set; }

    public ShortageStatus Status { get; private set; }

    public string? Notes { get; private set; }

    public DateTime DetectedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}
