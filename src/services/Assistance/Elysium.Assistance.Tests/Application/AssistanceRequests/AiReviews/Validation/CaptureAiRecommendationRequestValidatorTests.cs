using Elysium.Assistance.Application.AssistanceRequests
    .AiReviews.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.AiReviews.Validation;

public sealed class
    CaptureAiRecommendationRequestValidatorTests
{
    private readonly CaptureAiRecommendationRequestValidator _validator = new();

    private static readonly Guid SourceMessageId = Guid.Parse("a88d6f0f-6310-47dd-8573-8e3685919d76");

    private static readonly Guid CorrelationId = Guid.Parse("d3f22263-d472-46a9-95f7-9a2dde56e14a");

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var result = await _validator.ValidateAsync(
            CreateValidRequest());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task InvalidIntelligenceRowVersion_ReturnsError()
    {
        var request = CreateValidRequest() with
        {
            IntelligenceRowVersion = "not-base64"
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.IntelligenceRowVersion));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public async Task InvalidConfidence_ReturnsError(
        double confidence)
    {
        var request = CreateValidRequest() with
        {
            Confidence = (decimal)confidence
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Confidence));
    }

    [Fact]
    public async Task NonUtcGeneratedAt_ReturnsError()
    {
        var request = CreateValidRequest() with
        {
            GeneratedAtUtc = DateTime.Now
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.GeneratedAtUtc));
    }

    private static CaptureAiRecommendationRequest
    CreateValidRequest()
    {
        return new CaptureAiRecommendationRequest(
            Guid.NewGuid(),
            "AAAAAAAAAAE=",
            SourceMessageId,
            "AssistanceRequest",
            "MedicalPriority",
            "RuleBasedProvider",
            "1.0",
            0.91m,
            1,
            0.87m,
            "Medical priority is recommended.",
            DateTime.UtcNow,
            CorrelationId);
    }
}