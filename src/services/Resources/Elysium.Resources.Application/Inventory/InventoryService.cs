using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Application.Common;
using Elysium.Resources.Application.Exceptions;
using Elysium.Resources.Domain.InventoryLocations;
using Elysium.Resources.Domain.ResourceItems;
using Elysium.Resources.Domain.StockBalances;
using Elysium.Resources.Domain.StockTransactions;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Application.Inventory;

public sealed class InventoryService
{
    private readonly IResourcesDbContext _db;

    public InventoryService(IResourcesDbContext db)
    {
        _db = db;
    }

    public async Task<ResourceItemResponse> CreateResourceItemAsync(
        CreateResourceItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var exists = await _db.ResourceItems.AnyAsync(
            r => r.Code == request.Code.Trim().ToUpperInvariant(),
            cancellationToken);

        if (exists)
        {
            throw new ResourceServiceException(
                "A resource item with this code already exists.",
                409,
                ApplicationErrors.ConflictType);
        }

        var item = new ResourceItem(
            request.Code,
            request.Name,
            request.Unit,
            request.Description ?? string.Empty);

        _db.ResourceItems.Add(item);
        await _db.SaveChangesAsync(cancellationToken);

        return MapItem(item);
    }

    public async Task<InventoryLocationResponse> CreateInventoryLocationAsync(
        CreateInventoryLocationRequest request,
        CancellationToken cancellationToken = default)
    {
        var exists = await _db.InventoryLocations.AnyAsync(
            l => l.Code == request.Code.Trim().ToUpperInvariant(),
            cancellationToken);

        if (exists)
        {
            throw new ResourceServiceException(
                "An inventory location with this code already exists.",
                409,
                ApplicationErrors.ConflictType);
        }

        var location = new InventoryLocation(
            request.Code,
            request.Name,
            request.Latitude,
            request.Longitude);

        _db.InventoryLocations.Add(location);
        await _db.SaveChangesAsync(cancellationToken);

        return MapLocation(location);
    }

    public async Task<StockTransactionResponse> RecordStockTransactionAsync(
        RecordStockTransactionRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new ResourceServiceException(
                "Actor user ID is required.",
                400,
                ApplicationErrors.ValidationType);
        }

        var resourceExists = await _db.ResourceItems.AnyAsync(
            r => r.Id == request.ResourceItemId,
            cancellationToken);

        if (!resourceExists)
        {
            throw new ResourceServiceException(
                "Resource item was not found.",
                404,
                ApplicationErrors.NotFoundType);
        }

        var locationExists = await _db.InventoryLocations.AnyAsync(
            l => l.Id == request.InventoryLocationId,
            cancellationToken);

        if (!locationExists)
        {
            throw new ResourceServiceException(
                "Inventory location was not found.",
                404,
                ApplicationErrors.NotFoundType);
        }

        var transaction = new StockTransaction(
            request.ResourceItemId,
            request.InventoryLocationId,
            request.TransactionType,
            request.SignedQuantity,
            request.Reference,
            actorUserId,
            request.Reason);

        var balance = await GetOrCreateBalanceAsync(
            request.ResourceItemId,
            request.InventoryLocationId,
            cancellationToken);

        balance.ApplySignedQuantity(request.SignedQuantity);

        _db.StockTransactions.Add(transaction);
        await _db.SaveChangesAsync(cancellationToken);

        return MapTransaction(transaction);
    }

    public async Task<PagedResult<InventoryBalanceResponse>> GetInventoryAsync(
        Guid? resourceItemId,
        Guid? inventoryLocationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.StockBalances.AsNoTracking();

        if (resourceItemId.HasValue)
        {
            query = query.Where(b => b.ResourceItemId == resourceItemId);
        }

        if (inventoryLocationId.HasValue)
        {
            query = query.Where(b => b.InventoryLocationId == inventoryLocationId);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(b => b.ResourceItemId)
            .ThenBy(b => b.InventoryLocationId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new InventoryBalanceResponse(
                b.ResourceItemId,
                b.InventoryLocationId,
                b.QuantityOnHand,
                b.QuantityReserved,
                b.QuantityOnHand - b.QuantityReserved))
            .ToListAsync(cancellationToken);

        return new PagedResult<InventoryBalanceResponse>(items, page, pageSize, total);
    }

    public async Task<PagedResult<StockTransactionResponse>> GetStockTransactionsAsync(
        Guid? resourceItemId,
        Guid? inventoryLocationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.StockTransactions.AsNoTracking();

        if (resourceItemId.HasValue)
        {
            query = query.Where(t => t.ResourceItemId == resourceItemId);
        }

        if (inventoryLocationId.HasValue)
        {
            query = query.Where(t => t.InventoryLocationId == inventoryLocationId);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.RecordedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<StockTransactionResponse>(
            items.Select(MapTransaction).ToList(),
            page,
            pageSize,
            total);
    }

    public async Task<decimal> CalculateBalanceFromTransactionsAsync(
        Guid resourceItemId,
        Guid inventoryLocationId,
        CancellationToken cancellationToken = default)
    {
        return await _db.StockTransactions
            .AsNoTracking()
            .Where(t => t.ResourceItemId == resourceItemId
                        && t.InventoryLocationId == inventoryLocationId)
            .SumAsync(t => t.SignedQuantity, cancellationToken);
    }

    private async Task<StockBalance> GetOrCreateBalanceAsync(
        Guid resourceItemId,
        Guid inventoryLocationId,
        CancellationToken cancellationToken)
    {
        var balance = await _db.StockBalances.FirstOrDefaultAsync(
            b => b.ResourceItemId == resourceItemId
                 && b.InventoryLocationId == inventoryLocationId,
            cancellationToken);

        if (balance is not null)
        {
            return balance;
        }

        balance = new StockBalance(resourceItemId, inventoryLocationId);
        _db.StockBalances.Add(balance);
        return balance;
    }

    private static ResourceItemResponse MapItem(ResourceItem item) =>
        new(item.Id, item.Code, item.Name, item.Unit, item.Description, item.IsActive);

    private static InventoryLocationResponse MapLocation(InventoryLocation location) =>
        new(location.Id, location.Code, location.Name, location.Latitude, location.Longitude);

    private static StockTransactionResponse MapTransaction(StockTransaction transaction) =>
        new(
            transaction.Id,
            transaction.ResourceItemId,
            transaction.InventoryLocationId,
            transaction.TransactionType,
            transaction.SignedQuantity,
            transaction.Reference,
            transaction.Notes,
            transaction.RecordedByUserId,
            transaction.RecordedAtUtc);
}