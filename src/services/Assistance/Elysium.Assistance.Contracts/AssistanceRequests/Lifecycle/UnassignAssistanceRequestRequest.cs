namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record UnassignAssistanceRequestRequest(
    string Reason,
    string RowVersion);