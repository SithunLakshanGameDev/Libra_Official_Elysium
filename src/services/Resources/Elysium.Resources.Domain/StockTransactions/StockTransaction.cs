namespace Elysium.Resources.Domain.StockTransactions;

public sealed class StockTransaction
{
    private StockTransaction()
    {
    }

    public StockTransaction(
        Guid resourceItemId,
        Guid inventoryLocationId,
        StockTransactionType transactionType,
        decimal signedQuantity,
        string reference,
        Guid recordedByUserId,
        string? notes = null)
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

        if (signedQuantity == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(signedQuantity),
                "Quantity must not be zero.");
        }

        if (transactionType == StockTransactionType.Receipt && signedQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(signedQuantity),
                "Receipt quantity must be greater than zero.");
        }

        if (transactionType == StockTransactionType.Issue && signedQuantity >= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(signedQuantity),
                "Issue quantity must be less than zero.");
        }

        if (string.IsNullOrWhiteSpace(reference))
        {
            throw new ArgumentException("Reference is required.", nameof(reference));
        }

        if (recordedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Recorded-by user ID is required.",
                nameof(recordedByUserId));
        }

        Id = Guid.NewGuid();
        ResourceItemId = resourceItemId;
        InventoryLocationId = inventoryLocationId;
        TransactionType = transactionType;
        SignedQuantity = signedQuantity;
        Reference = reference.Trim();
        Notes = notes?.Trim();
        RecordedByUserId = recordedByUserId;
        RecordedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid ResourceItemId { get; private set; }

    public Guid InventoryLocationId { get; private set; }

    public StockTransactionType TransactionType { get; private set; }

    public decimal SignedQuantity { get; private set; }

    public string Reference { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public Guid RecordedByUserId { get; private set; }

    public DateTime RecordedAtUtc { get; private set; }
}
