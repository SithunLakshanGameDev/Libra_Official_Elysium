namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed class EvidenceMetadata
{
    private EvidenceMetadata()
    {
    }

    public EvidenceMetadata(
        Guid assistanceRequestId,
        string fileName,
        string contentType,
        long fileSizeBytes,
        string storageReference,
        Guid uploadedByUserId,
        string? description = null)
    {
        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException(
                "Evidence file name is required.",
                nameof(fileName));
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentException(
                "Evidence content type is required.",
                nameof(contentType));
        }

        if (fileSizeBytes <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fileSizeBytes),
                "Evidence file size must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(storageReference))
        {
            throw new ArgumentException(
                "Evidence storage reference is required.",
                nameof(storageReference));
        }

        if (uploadedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Uploader user ID is required.",
                nameof(uploadedByUserId));
        }

        Id = Guid.NewGuid();
        AssistanceRequestId = assistanceRequestId;
        FileName = fileName.Trim();
        ContentType = contentType.Trim();
        FileSizeBytes = fileSizeBytes;
        StorageReference = storageReference.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
        UploadedByUserId = uploadedByUserId;
        UploadedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long FileSizeBytes { get; private set; }

    public string StorageReference { get; private set; } =
        string.Empty;

    public string? Description { get; private set; }

    public Guid UploadedByUserId { get; private set; }

    public DateTime UploadedAtUtc { get; private set; }
}