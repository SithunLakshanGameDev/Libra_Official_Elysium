namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record TransitionAssistanceRequestRequest(
    string TargetStatus,
    string? Reason,
    string RowVersion);