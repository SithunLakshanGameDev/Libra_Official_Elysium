namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record AssistanceRequestStatusHistoryResponse(
    Guid Id,
    Guid AssistanceRequestId,
    string FromStatus,
    string ToStatus,
    string? Reason,
    Guid ChangedByUserId,
    DateTime ChangedAtUtc);