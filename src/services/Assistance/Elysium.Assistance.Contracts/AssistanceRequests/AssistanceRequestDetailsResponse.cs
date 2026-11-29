namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record AssistanceRequestDetailsResponse(
    Guid Id,
    string ReferenceNumber,
    Guid CrisisId,
    Guid? OperationalAreaId,
    Guid? RequesterUserId,
    string RequestType,
    string Description,
    int PeopleAffected,
    string Status,
    Guid? AssignedCoordinatorUserId,
    DateTime SubmittedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyCollection<EvidenceMetadataResponse> Evidence);

public sealed record EvidenceMetadataResponse(
    Guid Id,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference,
    string? Description,
    DateTime UploadedAtUtc);