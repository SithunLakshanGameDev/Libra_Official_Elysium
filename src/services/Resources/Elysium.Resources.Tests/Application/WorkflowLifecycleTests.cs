using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Application.Workflow;
using Elysium.Resources.Domain.StockTransactions;
using Elysium.Resources.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Tests.Application;

public sealed class WorkflowLifecycleTests
{
    [Fact]
    public async Task Reservation_Allocation_Dispatch_ReducesReservedAndOnHandStock()
    {
        await using var factory = await SqliteResourcesContextFactory.CreateAsync();
        var inventory = new InventoryService(factory.AsInterface());
        var workflow = new ReservationWorkflowService(factory.AsInterface());
        var actor = Guid.NewGuid();

        var item = await inventory.CreateResourceItemAsync(
            new CreateResourceItemRequest("med", "Medical kits", "each", "Kits"));
        var location = await inventory.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest("DEPOT", "Depot", null, null));

        await inventory.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                10,
                "RCP",
                "Initial"),
            actor);

        var assistanceRequestId = Guid.NewGuid();
        var reservation = await workflow.CreateReservationAsync(
            new CreateReservationRequest(
                item.Id,
                location.Id,
                assistanceRequestId,
                4,
                null));

        await workflow.ConfirmReservationAsync(reservation.Id);
        var allocation = await workflow.CreateAllocationAsync(
            new CreateAllocationRequest(reservation.Id, 4),
            actor);
        await workflow.ApproveAllocationAsync(allocation.Id);
        await workflow.CreateDispatchAsync(
            new CreateDispatchRequest(allocation.Id, "Crisis zone A"),
            actor);

        var balance = await factory.Context.StockBalances.SingleAsync();
        Assert.Equal(6, balance.QuantityOnHand);
        Assert.Equal(0, balance.QuantityReserved);
    }

    [Fact]
    public async Task ReleasedReservation_RestoresAvailability()
    {
        await using var factory = await SqliteResourcesContextFactory.CreateAsync();
        var inventory = new InventoryService(factory.AsInterface());
        var workflow = new ReservationWorkflowService(factory.AsInterface());
        var actor = Guid.NewGuid();

        var item = await inventory.CreateResourceItemAsync(
            new CreateResourceItemRequest("food", "Food packs", "pack", "Rations"));
        var location = await inventory.CreateInventoryLocationAsync(
            new CreateInventoryLocationRequest("A1", "Area 1", null, null));

        await inventory.RecordStockTransactionAsync(
            new RecordStockTransactionRequest(
                item.Id,
                location.Id,
                StockTransactionType.Receipt,
                5,
                "RCP",
                "Initial"),
            actor);

        var reservation = await workflow.CreateReservationAsync(
            new CreateReservationRequest(
                item.Id,
                location.Id,
                Guid.NewGuid(),
                3,
                null));

        await workflow.ReleaseReservationAsync(reservation.Id);

        var balance = await factory.Context.StockBalances.SingleAsync();
        Assert.Equal(5, balance.AvailableQuantity);
        Assert.Equal(0, balance.QuantityReserved);
    }
}