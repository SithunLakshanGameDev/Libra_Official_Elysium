using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Tests.Domain;

public sealed class AssistanceRequestAiReviewTests
{
    private static readonly DateTime GeneratedAtUtc =
        new(2026, 11, 21, 8, 0, 0, DateTimeKind.Utc);

    private static readonly DateTime ReceivedAtUtc =
        GeneratedAtUtc.AddMinutes(1);

    private static readonly Guid CorrelationId =
    Guid.Parse(
        "d3f22263-d472-46a9-95f7-9a2dde56e14a");

    private static readonly Guid SourceMessageId =
        Guid.Parse(
            "a88d6f0f-6310-47dd-8573-8e3685919d76");

    [Fact]
    public void Recommendation_WithValidValues_CreatesSnapshot()
    {
        var rowVersion =
            Convert.FromBase64String("AAAAAAAAAAE=");

        var recommendation = CreateRecommendation(
            rowVersion);

        Assert.NotEqual(Guid.Empty, recommendation.Id);
        Assert.Equal(
            "MedicalPriority",
            recommendation.RecommendationKind);
        Assert.Equal("TestProvider", recommendation.ProviderName);
        Assert.Equal("1.0", recommendation.ProviderVersion);
        Assert.Equal(0.91m, recommendation.Confidence);
        Assert.Equal(1, recommendation.RecommendedPriority);
        Assert.Equal(0.87m, recommendation.Score);
        Assert.Equal(CorrelationId, recommendation.CorrelationId);
        Assert.Equal(SourceMessageId,recommendation.SourceMessageId);
    }

    [Fact]
    public void Recommendation_CopiesIntelligenceRowVersion()
    {
        var rowVersion =
            Convert.FromBase64String("AAAAAAAAAAE=");

        var recommendation = CreateRecommendation(
            rowVersion);

        rowVersion[0] = 255;

        Assert.NotEqual(
            rowVersion[0],
            recommendation.IntelligenceRowVersion[0]);
    }

    [Fact]
    public void Recommendation_WithInvalidConfidence_Throws()
    {
        var action = () =>
            new AssistanceRequestAiRecommendation(
                Guid.NewGuid(),
                Guid.NewGuid(),
                [1],
                "AssistanceRequest",
                "MedicalPriority",
                "TestProvider",
                "1.0",
                1.01m,
                1,
                0.8m,
                "Explanation.",
                GeneratedAtUtc,
                ReceivedAtUtc,
                SourceMessageId,
                CorrelationId);

        Assert.Throws<
            ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Recommendation_ReceivedBeforeGenerated_Throws()
    {
        var action = () =>
            new AssistanceRequestAiRecommendation(
                Guid.NewGuid(),
                Guid.NewGuid(),
                [1],
                "AssistanceRequest",
                "MedicalPriority",
                "TestProvider",
                "1.0",
                0.9m,
                1,
                0.8m,
                "Explanation.",
                GeneratedAtUtc,
                GeneratedAtUtc.AddSeconds(-1),
                SourceMessageId,
                CorrelationId);

        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData(AiReviewDecision.Approved, false, false, true)]
    [InlineData(AiReviewDecision.Modified, true, false, true)]
    [InlineData(AiReviewDecision.Rejected, true, false, true)]
    [InlineData(AiReviewDecision.Deferred, false, true, false)]
    public void Policy_FirstReview_ReturnsExpectedRules(
        AiReviewDecision decision,
        bool overrideReasonRequired,
        bool explanationRequired,
        bool isFinal)
    {
        var result =
            AssistanceRequestAiReviewPolicy.Evaluate(
                decision,
                latestDecision: null);

        Assert.True(result.IsAllowed);
        Assert.Equal(
            overrideReasonRequired,
            result.OverrideReasonRequired);
        Assert.Equal(
            explanationRequired,
            result.ReviewExplanationRequired);
        Assert.Equal(isFinal, result.IsFinalDecision);
    }

    [Theory]
    [InlineData(AiReviewDecision.Approved)]
    [InlineData(AiReviewDecision.Modified)]
    [InlineData(AiReviewDecision.Rejected)]
    public void Policy_AfterDeferred_AllowsFinalDecision(
        AiReviewDecision finalDecision)
    {
        var result =
            AssistanceRequestAiReviewPolicy.Evaluate(
                finalDecision,
                AiReviewDecision.Deferred);

        Assert.True(result.IsAllowed);
        Assert.True(result.IsFinalDecision);
    }

    [Theory]
    [InlineData(AiReviewDecision.Approved)]
    [InlineData(AiReviewDecision.Modified)]
    [InlineData(AiReviewDecision.Rejected)]
    public void Policy_AfterFinalDecision_RejectsAnotherReview(
        AiReviewDecision latestDecision)
    {
        var result =
            AssistanceRequestAiReviewPolicy.Evaluate(
                AiReviewDecision.Approved,
                latestDecision);

        Assert.False(result.IsAllowed);
        Assert.Contains(
            "final",
            result.Error!,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Policy_DeferredAfterDeferred_IsRejected()
    {
        var result =
            AssistanceRequestAiReviewPolicy.Evaluate(
                AiReviewDecision.Deferred,
                AiReviewDecision.Deferred);

        Assert.False(result.IsAllowed);
    }

    [Fact]
    public void Review_Approved_CreatesFinalRecord()
    {
        var review = CreateReview(
            AiReviewDecision.Approved);

        Assert.True(review.IsFinalDecision);
        Assert.False(review.WasOverridden);
        Assert.Null(review.OverrideReason);
    }

    [Theory]
    [InlineData(AiReviewDecision.Modified)]
    [InlineData(AiReviewDecision.Rejected)]
    public void Review_OverrideWithoutReason_Throws(
        AiReviewDecision decision)
    {
        var action = () => CreateReview(
            decision,
            overrideReason: null,
            modifiedPriority:
                decision == AiReviewDecision.Modified
                    ? 2
                    : null);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Review_ModifiedWithoutChangedField_Throws()
    {
        var action = () => CreateReview(
            AiReviewDecision.Modified,
            overrideReason:
                "The original priority was insufficient.");

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Review_ModifiedWithReasonAndPriority_Succeeds()
    {
        var review = CreateReview(
            AiReviewDecision.Modified,
            overrideReason:
                "The original priority was insufficient.",
            modifiedPriority: 2);

        Assert.True(review.IsFinalDecision);
        Assert.True(review.WasOverridden);
        Assert.Equal(2, review.ModifiedPriority);
    }

    [Fact]
    public void Review_RejectedWithReason_Succeeds()
    {
        var review = CreateReview(
            AiReviewDecision.Rejected,
            overrideReason:
                "The recommendation conflicts with verified evidence.");

        Assert.True(review.IsFinalDecision);
        Assert.True(review.WasOverridden);
    }

    [Fact]
    public void Review_DeferredWithoutNotes_Throws()
    {
        var action = () => CreateReview(
            AiReviewDecision.Deferred,
            reviewNotes: null);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Review_DeferredWithNotes_Succeeds()
    {
        var review = CreateReview(
            AiReviewDecision.Deferred,
            reviewNotes:
                "Additional evidence must be collected.");

        Assert.False(review.IsFinalDecision);
        Assert.False(review.WasOverridden);
    }

    [Fact]
    public void Review_ModifiedFieldsForApprovedDecision_Throws()
    {
        var action = () => CreateReview(
            AiReviewDecision.Approved,
            modifiedPriority: 2);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Review_WithEmptyReviewer_Throws()
    {
        var action = () =>
            new AssistanceRequestAiReview(
                assistanceRequestId: Guid.NewGuid(),
                aiRecommendationSnapshotId: Guid.NewGuid(),
                intelligenceRecommendationId: Guid.NewGuid(),
                reviewSequence: 1,
                decision: AiReviewDecision.Approved,
                reviewerUserId: Guid.Empty,
                reviewedAtUtc: DateTime.UtcNow,
                correlationId: CorrelationId);

        var exception =
            Assert.Throws<ArgumentException>(action);

        Assert.Equal(
            "reviewerUserId",
            exception.ParamName);
    }

    [Fact]
    public void Review_WithNonUtcTimestamp_Throws()
    {
        var action = () =>
            new AssistanceRequestAiReview(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                1,
                AiReviewDecision.Approved,
                Guid.NewGuid(),
                DateTime.Now,
                CorrelationId);

        Assert.Throws<ArgumentException>(action);
    }

    private static AssistanceRequestAiRecommendation
    CreateRecommendation(
        byte[] rowVersion)
    {
        return new AssistanceRequestAiRecommendation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            rowVersion,
            "AssistanceRequest",
            "MedicalPriority",
            "TestProvider",
            "1.0",
            0.91m,
            1,
            0.87m,
            "The request should receive medical priority.",
            GeneratedAtUtc,
            ReceivedAtUtc,
            SourceMessageId,
            CorrelationId);
    }

    private static AssistanceRequestAiReview CreateReview(AiReviewDecision decision,string? overrideReason = null,string? reviewNotes = null,int? modifiedPriority = null,Guid? modifiedCoordinatorUserId = null)
    {
        return new AssistanceRequestAiReview(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            1,
            decision,
            Guid.NewGuid(),
            DateTime.UtcNow,
            CorrelationId,
            overrideReason,
            reviewNotes,
            modifiedPriority,
            modifiedCoordinatorUserId);
    }
}