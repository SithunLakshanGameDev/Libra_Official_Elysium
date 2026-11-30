using Elysium.Resources.Application.Exceptions;
using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Application.Workflow;
using Elysium.Resources.Domain.StockTransactions;
using Elysium.Resources.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Tests.Application;

public sealed class ConcurrentReservationTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task CompetingReservations_OnSingleUnitStock_YieldOneWinnerAndOneShortage(int iteration)
    {
        await using var factory = await SqliteResourcesContextFactory.CreateAsync();
        var inventory = new InventoryService(factory.AsInterface());
        var workflow = new ReservationWorkflowService(factory.AsInterface());
        var actor = Guid.NewGuid();

        var item = await inventory.CreateResourceItemAsync(
            new CreateResourceItemRequest($"u-{iteration}", "Unit stock", "each", "Limited"));
        var location = await inventory.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest($"loc-{iteration}", "Site", null, null));

        await inventory.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                1,
                "ONE",
                "Single unit"),
            actor);

        var first = await workflow.CreateReservationAsync(
            new CreateReservationRequest(
                item.Id,
                location.Id,
                Guid.NewGuid(),
                1,
                null));

        var secondFailed = false;
        try
        {
            await workflow.CreateReservationAsync(
                new CreateReservationRequest(
                    item.Id,
                    location.Id,
                    Guid.NewGuid(),
                    1,
                    null));
        }
        catch (ResourceServiceException ex) when (ex.StatusCode == 409)
        {
            secondFailed = true;
        }

        var reservationCount = await factory.Context.Reservations.CountAsync();
        var shortageCount = await factory.Context.Shortages.CountAsync();
        var balance = await factory.Context.StockBalances.SingleAsync();

        Assert.Equal(1, reservationCount);
        Assert.Equal(1, shortageCount);
        Assert.True(secondFailed);
        Assert.Equal(first.Id, await factory.Context.Reservations.Select(r => r.Id).SingleAsync());
        Assert.Equal(1, balance.QuantityOnHand);
        Assert.Equal(1, balance.QuantityReserved);
        Assert.True(balance.AvailableQuantity >= 0);
    }
}