using Elysium.Resources.Domain.StockTransactions;

namespace Elysium.Resources.Application.Inventory;

public sealed record CreateResourceItemRequest(string Code, string Name, string Unit, string? Description);

public sealed record ResourceItemResponse(
    Guid Id,
    string Code,
    string Name,
    string Unit,
    string Description,
    bool IsActive);

public sealed record CreateInventoryLocationRequest(
    string Code,
    string Name,
    decimal? Latitude,
    decimal? Longitude);

public sealed record InventoryLocationResponse(
    Guid Id,
    string Code,
    string Name,
    decimal? Latitude,
    decimal? Longitude);

public sealed record RecordStockTransactionRequest(
    Guid ResourceItemId,
    Guid InventoryLocationId,
    StockTransactionType TransactionType,
    decimal SignedQuantity,
    string Reference,
    string? Reason);

public sealed record StockTransactionResponse(
    Guid Id,
    Guid ResourceItemId,
    Guid InventoryLocationId,
    StockTransactionType TransactionType,
    decimal SignedQuantity,
    string Reference,
    string? Reason,
    Guid RecordedByUserId,
    DateTime RecordedAtUtc);

public sealed record InventoryBalanceResponse(
    Guid ResourceItemId,
    Guid InventoryLocationId,
    decimal QuantityOnHand,
    decimal QuantityReserved,
    decimal AvailableQuantity);