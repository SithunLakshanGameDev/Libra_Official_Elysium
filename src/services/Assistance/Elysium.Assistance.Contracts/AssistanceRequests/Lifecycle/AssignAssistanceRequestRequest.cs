namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record AssignAssistanceRequestRequest(
    Guid CoordinatorUserId,
    string? Reason,
    string RowVersion);