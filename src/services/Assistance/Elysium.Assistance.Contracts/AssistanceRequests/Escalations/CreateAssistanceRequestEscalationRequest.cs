namespace Elysium.Assistance.Contracts.AssistanceRequests.Escalations;

public sealed record CreateAssistanceRequestEscalationRequest(
    string Priority,
    string Reason);