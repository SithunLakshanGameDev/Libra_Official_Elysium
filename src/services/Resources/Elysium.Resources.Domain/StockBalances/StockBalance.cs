namespace Elysium.Resources.Domain.StockBalances;

public sealed class StockBalance
{
    private StockBalance()
    {
    }

    public StockBalance(Guid resourceItemId, Guid inventoryLocationId)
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

        Id = Guid.NewGuid();
        ResourceItemId = resourceItemId;
        InventoryLocationId = inventoryLocationId;
        QuantityOnHand = 0;
        QuantityReserved = 0;
        UpdatedAtUtc = DateTime.UtcNow;
        RowVersion = new byte[8];
    }

    public Guid Id { get; private set; }

    public Guid ResourceItemId { get; private set; }

    public Guid InventoryLocationId { get; private set; }

    public decimal QuantityOnHand { get; private set; }

    public decimal QuantityReserved { get; private set; }

    public decimal AvailableQuantity => QuantityOnHand - QuantityReserved;

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void ApplySignedQuantity(decimal signedQuantity)
    {
        var nextOnHand = QuantityOnHand + signedQuantity;
        if (nextOnHand < 0)
        {
            throw new InvalidOperationException("Stock on hand cannot become negative.");
        }

        QuantityOnHand = nextOnHand;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reserve(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Reserved quantity must be greater than zero.");
        }

        if (AvailableQuantity < quantity)
        {
            throw new InvalidOperationException("Insufficient available stock to reserve.");
        }

        QuantityReserved += quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ReleaseReservation(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Released quantity must be greater than zero.");
        }

        if (QuantityReserved < quantity)
        {
            throw new InvalidOperationException("Cannot release more than the reserved quantity.");
        }

        QuantityReserved -= quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void CommitDispatch(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Dispatched quantity must be greater than zero.");
        }

        if (QuantityReserved < quantity || QuantityOnHand < quantity)
        {
            throw new InvalidOperationException("Cannot dispatch more than reserved or on-hand stock.");
        }

        QuantityReserved -= quantity;
        QuantityOnHand -= quantity;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}