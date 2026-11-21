namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record EvidenceMetadataRequest(
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference,
    string? Description);
