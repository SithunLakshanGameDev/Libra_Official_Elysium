namespace Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

public sealed record CloseAssistanceRequestRequest(
    string ClosureReason,
    string RowVersion);