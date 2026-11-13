namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record SubmitAssistanceRequestRequest(
    Guid CrisisId,
    Guid? OperationalAreaId,
    string RequestType,
    string Description,
    int PeopleAffected,
    IReadOnlyCollection<EvidenceMetadataRequest>? Evidence);
