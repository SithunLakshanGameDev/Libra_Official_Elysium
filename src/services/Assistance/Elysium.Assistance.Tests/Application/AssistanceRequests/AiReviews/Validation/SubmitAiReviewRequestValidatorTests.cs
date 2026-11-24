using Elysium.Assistance.Application.AssistanceRequests
    .AiReviews.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.AiReviews.Validation;

public sealed class SubmitAiReviewRequestValidatorTests
{
    private readonly SubmitAiReviewRequestValidator
        _validator = new();
    private static readonly Guid CorrelationId = Guid.Parse("d3f22263-d472-46a9-95f7-9a2dde56e14a");

    [Theory]
    [InlineData("Approved")]
    [InlineData("Modified")]
    [InlineData("Rejected")]
    [InlineData("Deferred")]
    [InlineData("approved")]
    public async Task SupportedDecision_IsRecognized(
        string decision)
    {
        var request = CreateValidRequest(decision);

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ModifiedWithoutReason_ReturnsError()
    {
        var request = CreateValidRequest("Modified") with
        {
            OverrideReason = null
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.OverrideReason));
    }

    [Fact]
    public async Task ModifiedWithoutChangedValue_ReturnsError()
    {
        var request = CreateValidRequest("Modified") with
        {
            ModifiedPriority = null,
            ModifiedCoordinatorUserId = null
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RejectedWithoutReason_ReturnsError()
    {
        var request = CreateValidRequest("Rejected") with
        {
            OverrideReason = null
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.OverrideReason));
    }

    [Fact]
    public async Task DeferredWithoutNotes_ReturnsError()
    {
        var request = CreateValidRequest("Deferred") with
        {
            ReviewNotes = null
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.ReviewNotes));
    }

    [Fact]
    public async Task ApprovedWithModifiedValues_ReturnsError()
    {
        var request = CreateValidRequest("Approved") with
        {
            ModifiedPriority = 2
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task InvalidAssistanceRowVersion_ReturnsError()
    {
        var request = CreateValidRequest("Approved") with
        {
            AssistanceRequestRowVersion = "invalid"
        };

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(
                    request.AssistanceRequestRowVersion));
    }

    private static SubmitAiReviewRequest
    CreateValidRequest(
        string decision)
    {
        return decision.ToLowerInvariant() switch
        {
            "modified" =>
                new SubmitAiReviewRequest(
                    Guid.NewGuid(),
                    "AAAAAAAAAAE=",
                    "AAAAAAAAAAI=",
                    decision,
                    "Priority was understated.",
                    null,
                    2,
                    null,
                    CorrelationId),

            "rejected" =>
                new SubmitAiReviewRequest(
                    Guid.NewGuid(),
                    "AAAAAAAAAAE=",
                    "AAAAAAAAAAI=",
                    decision,
                    "Recommendation conflicts with evidence.",
                    null,
                    null,
                    null,
                    CorrelationId),

            "deferred" =>
                new SubmitAiReviewRequest(
                    Guid.NewGuid(),
                    "AAAAAAAAAAE=",
                    "AAAAAAAAAAI=",
                    decision,
                    null,
                    "Additional evidence is required.",
                    null,
                    null,
                    CorrelationId),

            _ =>
                new SubmitAiReviewRequest(
                    Guid.NewGuid(),
                    "AAAAAAAAAAE=",
                    "AAAAAAAAAAI=",
                    decision,
                    null,
                    null,
                    null,
                    null,
                    CorrelationId)
        };
    }
}