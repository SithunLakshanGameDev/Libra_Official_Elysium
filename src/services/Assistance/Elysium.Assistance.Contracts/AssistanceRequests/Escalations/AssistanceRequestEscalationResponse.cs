namespace Elysium.Assistance.Contracts.AssistanceRequests.Escalations;

public sealed record AssistanceRequestEscalationResponse(
    Guid Id,
    Guid AssistanceRequestId,
    string Priority,
    string Reason,
    Guid EscalatedByUserId,
    DateTime EscalatedAtUtc,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAtUtc,
    string? Resolution,
    bool IsResolved);