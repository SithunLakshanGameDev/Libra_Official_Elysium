namespace Elysium.Resources.Application.Workflow;

public sealed record CreateReservationRequest(
    Guid ResourceItemId,
    Guid InventoryLocationId,
    Guid AssistanceRequestId,
    decimal Quantity,
    DateTime? ExpiresAtUtc);

public sealed record ReservationResponse(
    Guid Id,
    Guid ResourceItemId,
    Guid InventoryLocationId,
    Guid AssistanceRequestId,
    decimal Quantity,
    string Status,
    DateTime CreatedAtUtc);

public sealed record CreateAllocationRequest(Guid ReservationId, decimal Quantity);

public sealed record AllocationResponse(
    Guid Id,
    Guid ReservationId,
    Guid AssistanceRequestId,
    decimal Quantity,
    string Status,
    DateTime AllocatedAtUtc);

public sealed record CreateDispatchRequest(
    Guid AllocationId,
    string DestinationDescription);

public sealed record DispatchResponse(
    Guid Id,
    Guid AllocationId,
    decimal Quantity,
    string Status,
    DateTime CreatedAtUtc);

public sealed record AllocationResultResponse(
    bool Succeeded,
    Guid? ResourceItemId,
    Guid? ReservationId,
    Guid? AllocationId,
    Guid AssistanceRequestId,
    string? FailureReason,
    Guid? ShortageId);