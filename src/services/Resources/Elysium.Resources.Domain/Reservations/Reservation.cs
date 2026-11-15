namespace Elysium.Resources.Domain.Reservations;

public sealed class Reservation
{
    private Reservation()
    {
    }

    public Reservation(
        Guid resourceItemId,
        Guid inventoryLocationId,
        Guid assistanceRequestId,
        decimal quantity,
        DateTime? expiresAtUtc = null)
    {
        if (resourceItemId == Guid.Empty)
        {
            throw new ArgumentException("Resource item ID is required.", nameof(resourceItemId));
        }

        if (inventoryLocationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Inventory location ID is required.",
                nameof(inventoryLocationId));
        }

        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Reserved quantity must be greater than zero.");
        }

        Id = Guid.NewGuid();
        ResourceItemId = resourceItemId;
        InventoryLocationId = inventoryLocationId;
        AssistanceRequestId = assistanceRequestId;
        Quantity = quantity;
        Status = ReservationStatus.Pending;
        ExpiresAtUtc = expiresAtUtc.HasValue ? EnsureUtc(expiresAtUtc.Value) : null;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
        RowVersion = new byte[8];
    }

    public Guid Id { get; private set; }

    public Guid ResourceItemId { get; private set; }

    public Guid InventoryLocationId { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public decimal Quantity { get; private set; }

    public ReservationStatus Status { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void Confirm()
    {
        if (Status != ReservationStatus.Pending)
        {
            throw new InvalidOperationException("Only pending reservations can be confirmed.");
        }

        Status = ReservationStatus.Confirmed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Release()
    {
        if (Status is ReservationStatus.Released
            or ReservationStatus.Cancelled
            or ReservationStatus.FullyAllocated)
        {
            throw new InvalidOperationException("Reservation cannot be released in its current state.");
        }

        Status = ReservationStatus.Released;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkPartiallyAllocated()
    {
        if (Status is not (ReservationStatus.Confirmed or ReservationStatus.PartiallyAllocated))
        {
            throw new InvalidOperationException("Reservation is not eligible for allocation.");
        }

        Status = ReservationStatus.PartiallyAllocated;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkFullyAllocated()
    {
        Status = ReservationStatus.FullyAllocated;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static DateTime EnsureUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Utc
            ? value
            : value.ToUniversalTime();
    }
}