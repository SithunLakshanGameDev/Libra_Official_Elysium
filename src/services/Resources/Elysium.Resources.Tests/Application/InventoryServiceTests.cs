using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Domain.StockTransactions;
using Elysium.Resources.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Tests.Application;

public sealed class InventoryServiceTests
{
    [Fact]
    public async Task StockBalance_MatchesTransactionHistory()
    {
        await using var factory = await SqliteResourcesContextFactory.CreateAsync();
        var service = new InventoryService(factory.AsInterface());
        var actor = Guid.NewGuid();

        var item = await service.CreateResourceItemAsync(
            new CreateResourceItemRequest("wat", "Water", "litre", "Drinking water"));
        var location = await service.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest("WH1", "Warehouse 1", null, null));

        await service.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                100,
                "INIT",
                "Opening stock"),
            actor);

        await service.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Issue,
                -25,
                "ISS-1",
                "Field delivery"),
            actor);

        var balance = await factory.Context.StockBalances.SingleAsync();
        var sum = await service.CalculateBalanceFromTransactionsAsync(item.Id, location.Id);

        Assert.Equal(75, balance.QuantityOnHand);
        Assert.Equal(sum, balance.QuantityOnHand);
    }
}