namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record AssistanceRequestSummaryResponse(
    Guid Id,
    string ReferenceNumber,
    Guid CrisisId,
    string RequestType,
    int PeopleAffected,
    string Status,
    DateTime SubmittedAtUtc);