using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Domain;

public sealed class EvidenceMetadataTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesMetadata()
    {
        var requestId = Guid.NewGuid();
        var uploaderId = Guid.NewGuid();

        var evidence = new EvidenceMetadata(
            requestId,
            "medical-report.pdf",
            "application/pdf",
            2048,
            "evidence/requests/medical-report.pdf",
            uploaderId,
            "Medical report supplied by requester.");

        Assert.NotEqual(Guid.Empty, evidence.Id);
        Assert.Equal(requestId, evidence.AssistanceRequestId);
        Assert.Equal("medical-report.pdf", evidence.FileName);
        Assert.Equal("application/pdf", evidence.ContentType);
        Assert.Equal(2048, evidence.FileSizeBytes);
        Assert.Equal(uploaderId, evidence.UploadedByUserId);
        Assert.Equal(DateTimeKind.Utc, evidence.UploadedAtUtc.Kind);
    }

    [Fact]
    public void Constructor_WithEmptyRequestId_ThrowsException()
    {
        var action = () => new EvidenceMetadata(
            Guid.Empty,
            "photo.jpg",
            "image/jpeg",
            1024,
            "evidence/requests/photo.jpg",
            Guid.NewGuid());

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Constructor_WithZeroFileSize_ThrowsException()
    {
        var action = () => new EvidenceMetadata(
            Guid.NewGuid(),
            "photo.jpg",
            "image/jpeg",
            0,
            "evidence/requests/photo.jpg",
            Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_WithEmptyUploaderId_ThrowsException()
    {
        var action = () => new EvidenceMetadata(
            Guid.NewGuid(),
            "photo.jpg",
            "image/jpeg",
            1024,
            "evidence/requests/photo.jpg",
            Guid.Empty);

        Assert.Throws<ArgumentException>(action);
    }
}