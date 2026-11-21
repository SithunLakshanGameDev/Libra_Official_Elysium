using Elysium.Assistance.Application.AssistanceRequests.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class EvidenceMetadataRequestValidatorTests
{
    private readonly EvidenceMetadataRequestValidator _validator =
        new();

    [Fact]
    public async Task ValidJpegMetadata_PassesValidation()
    {
        var evidence = CreateValidEvidence();

        var result = await _validator.ValidateAsync(evidence);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UnsupportedContentType_ReturnsFieldError()
    {
        var evidence = CreateValidEvidence() with
        {
            ContentType = "application/x-msdownload"
        };

        var result = await _validator.ValidateAsync(evidence);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "ContentType");
    }

    [Fact]
    public async Task FileAboveTenMegabytes_ReturnsFieldError()
    {
        var evidence = CreateValidEvidence() with
        {
            FileSizeBytes = (10 * 1024 * 1024) + 1
        };

        var result = await _validator.ValidateAsync(evidence);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "FileSizeBytes");
    }

    [Fact]
    public async Task FileNameContainingPath_ReturnsFieldError()
    {
        var evidence = CreateValidEvidence() with
        {
            FileName = "../private/identity.jpg"
        };

        var result = await _validator.ValidateAsync(evidence);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "FileName");
    }

    private static EvidenceMetadataRequest CreateValidEvidence()
    {
        return new EvidenceMetadataRequest(
            "medical-report.jpg",
            "image/jpeg",
            1024,
            "evidence/medical-report",
            "Medical report supplied by requester.");
    }
}