namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record AssistanceRequestLifecycleResponse(
    Guid Id,
    string Status,
    Guid? AssignedCoordinatorUserId,
    Guid? ClosedByUserId,
    DateTime? ClosedAtUtc,
    string? ClosureReason,
    string RowVersion);