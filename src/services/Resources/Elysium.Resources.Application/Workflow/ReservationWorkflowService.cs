using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Application.Common;
using Elysium.Resources.Application.Exceptions;
using Elysium.Resources.Domain.Allocations;
using Elysium.Resources.Domain.Dispatches;
using Elysium.Resources.Domain.Reservations;
using Elysium.Resources.Domain.Shortages;
using Elysium.Resources.Domain.StockTransactions;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Application.Workflow;

public sealed class ReservationWorkflowService
{
    private readonly IResourcesDbContext _db;

    public ReservationWorkflowService(IResourcesDbContext db)
    {
        _db = db;
    }

    public async Task<ReservationResponse> CreateReservationAsync(
        CreateReservationRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var balance = await GetBalanceRequiredAsync(
                request.ResourceItemId,
                request.InventoryLocationId,
                cancellationToken);

            balance.Reserve(request.Quantity);

            var reservation = new Reservation(
                request.ResourceItemId,
                request.InventoryLocationId,
                request.AssistanceRequestId,
                request.Quantity,
                request.ExpiresAtUtc);

            _db.Reservations.Add(reservation);
            await _db.SaveChangesAsync(cancellationToken);

            return MapReservation(reservation);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Insufficient"))
        {
            var balance = await GetBalanceRequiredAsync(
                request.ResourceItemId,
                request.InventoryLocationId,
                cancellationToken);

            var shortage = new Shortage(
                request.ResourceItemId,
                request.InventoryLocationId,
                request.AssistanceRequestId,
                request.Quantity,
                balance.AvailableQuantity,
                "Insufficient stock for reservation.");

            _db.Shortages.Add(shortage);
            await _db.SaveChangesAsync(cancellationToken);

            throw new ResourceServiceException(
                "Insufficient stock to reserve the requested quantity.",
                409,
                ApplicationErrors.ConflictType);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ResourceServiceException(
                "A concurrent update changed stock availability. Retry the reservation.",
                409,
                ApplicationErrors.ConflictType);
        }
    }

    public async Task<ReservationResponse> ConfirmReservationAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await GetReservationAsync(reservationId, cancellationToken);

        try
        {
            reservation.Confirm();
        }
        catch (InvalidOperationException ex)
        {
            throw new ResourceServiceException(ex.Message, 422, ApplicationErrors.StateType);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return MapReservation(reservation);
    }

    public async Task<ReservationResponse> ReleaseReservationAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await GetReservationAsync(reservationId, cancellationToken);
        var balance = await GetBalanceRequiredAsync(
            reservation.ResourceItemId,
            reservation.InventoryLocationId,
            cancellationToken);

        try
        {
            reservation.Release();
            balance.ReleaseReservation(reservation.Quantity);
        }
        catch (InvalidOperationException ex)
        {
            throw new ResourceServiceException(ex.Message, 422, ApplicationErrors.StateType);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return MapReservation(reservation);
    }

    public async Task<AllocationResponse> CreateAllocationAsync(
        CreateAllocationRequest request,
        Guid allocatorUserId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await GetReservationAsync(request.ReservationId, cancellationToken);

        if (reservation.Status is not (ReservationStatus.Confirmed
            or ReservationStatus.PartiallyAllocated))
        {
            throw new ResourceServiceException(
                "Allocations require a confirmed reservation.",
                422,
                ApplicationErrors.StateType);
        }

        var allocatedSoFar = await _db.Allocations
            .Where(a => a.ReservationId == reservation.Id
                        && a.Status != AllocationStatus.Cancelled)
            .SumAsync(a => a.Quantity, cancellationToken);

        if (allocatedSoFar + request.Quantity > reservation.Quantity)
        {
            throw new ResourceServiceException(
                "Allocation would exceed the reserved quantity.",
                409,
                ApplicationErrors.ConflictType);
        }

        var allocation = new Allocation(
            reservation.Id,
            reservation.AssistanceRequestId,
            request.Quantity,
            allocatorUserId);

        _db.Allocations.Add(allocation);

        reservation.MarkPartiallyAllocated();
        if (allocatedSoFar + request.Quantity == reservation.Quantity)
        {
            reservation.MarkFullyAllocated();
        }

        await _db.SaveChangesAsync(cancellationToken);
        return MapAllocation(allocation);
    }

    public async Task<AllocationResponse> ApproveAllocationAsync(
        Guid allocationId,
        CancellationToken cancellationToken = default)
    {
        var allocation = await _db.Allocations.FirstOrDefaultAsync(
            a => a.Id == allocationId,
            cancellationToken)
            ?? throw new ResourceServiceException(
                "Allocation was not found.",
                404,
                ApplicationErrors.NotFoundType);

        try
        {
            allocation.Approve();
        }
        catch (InvalidOperationException ex)
        {
            throw new ResourceServiceException(ex.Message, 422, ApplicationErrors.StateType);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return MapAllocation(allocation);
    }

    public async Task<DispatchResponse> CreateDispatchAsync(
        CreateDispatchRequest request,
        Guid dispatcherUserId,
        CancellationToken cancellationToken = default)
    {
        var allocation = await _db.Allocations.FirstOrDefaultAsync(
            a => a.Id == request.AllocationId,
            cancellationToken)
            ?? throw new ResourceServiceException(
                "Allocation was not found.",
                404,
                ApplicationErrors.NotFoundType);

        if (allocation.Status != AllocationStatus.Approved)
        {
            throw new ResourceServiceException(
                "Dispatch requires an approved allocation.",
                422,
                ApplicationErrors.StateType);
        }

        var reservation = await GetReservationAsync(allocation.ReservationId, cancellationToken);
        var balance = await GetBalanceRequiredAsync(
            reservation.ResourceItemId,
            reservation.InventoryLocationId,
            cancellationToken);

        var dispatch = new Dispatch(
            allocation.Id,
            reservation.InventoryLocationId,
            allocation.Quantity,
            request.DestinationDescription,
            dispatcherUserId);

        balance.CommitDispatch(allocation.Quantity);

        var issue = new StockTransaction(
            reservation.ResourceItemId,
            reservation.InventoryLocationId,
            StockTransactionType.Issue,
            -allocation.Quantity,
            $"Dispatch-{dispatch.Id}",
            dispatcherUserId,
            request.DestinationDescription);

        allocation.MarkDispatched();
        _db.Dispatches.Add(dispatch);
        _db.StockTransactions.Add(issue);
        await _db.SaveChangesAsync(cancellationToken);

        return MapDispatch(dispatch);
    }

    private async Task<Reservation> GetReservationAsync(
        Guid reservationId,
        CancellationToken cancellationToken)
    {
        return await _db.Reservations.FirstOrDefaultAsync(
                   r => r.Id == reservationId,
                   cancellationToken)
               ?? throw new ResourceServiceException(
                   "Reservation was not found.",
                   404,
                   ApplicationErrors.NotFoundType);
    }

    private async Task<Domain.StockBalances.StockBalance> GetBalanceRequiredAsync(
        Guid resourceItemId,
        Guid inventoryLocationId,
        CancellationToken cancellationToken)
    {
        return await _db.StockBalances.FirstOrDefaultAsync(
                   b => b.ResourceItemId == resourceItemId
                        && b.InventoryLocationId == inventoryLocationId,
                   cancellationToken)
               ?? throw new ResourceServiceException(
                   "Stock balance was not found for the resource and location.",
                   404,
                   ApplicationErrors.NotFoundType);
    }

    private static ReservationResponse MapReservation(Reservation reservation) =>
        new(
            reservation.Id,
            reservation.ResourceItemId,
            reservation.InventoryLocationId,
            reservation.AssistanceRequestId,
            reservation.Quantity,
            reservation.Status.ToString(),
            reservation.CreatedAtUtc);

    private static AllocationResponse MapAllocation(Allocation allocation) =>
        new(
            allocation.Id,
            allocation.ReservationId,
            allocation.AssistanceRequestId,
            allocation.Quantity,
            allocation.Status.ToString(),
            allocation.AllocatedAtUtc);

    private static DispatchResponse MapDispatch(Dispatch dispatch) =>
        new(
            dispatch.Id,
            dispatch.AllocationId,
            dispatch.Quantity,
            dispatch.Status.ToString(),
            dispatch.CreatedAtUtc);
}