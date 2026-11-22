namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record AssistanceRequestSubmitted(
    Guid AssistanceRequestId,
    string ReferenceNumber,
    Guid CrisisId,
    Guid? OperationalAreaId,
    string RequestType,
    int PeopleAffected,
    Guid RequesterUserId,
    DateTime SubmittedAtUtc);