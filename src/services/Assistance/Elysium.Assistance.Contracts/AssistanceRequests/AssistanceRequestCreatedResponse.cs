namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record AssistanceRequestCreatedResponse(
    Guid Id,
    string ReferenceNumber);