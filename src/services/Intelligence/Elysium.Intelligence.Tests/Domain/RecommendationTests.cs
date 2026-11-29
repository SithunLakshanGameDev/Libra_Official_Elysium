using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Tests.Domain;

public sealed class RecommendationTests
{
    [Fact]
    public void Constructor_ForPriority_WaitsForHumanReview()
    {
        var recommendation = CreatePriority();

        Assert.NotEqual(Guid.Empty, recommendation.Id);
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
        Assert.Equal(PriorityLevel.High, recommendation.Priority);
        Assert.Equal(0.7100m, recommendation.Score);
        Assert.True(recommendation.RequiresHumanReview);
        Assert.Equal(DateTimeKind.Utc, recommendation.CreatedAtUtc.Kind);
        Assert.NotEqual(RecommendationStatus.Rejected, recommendation.Status);
    }

    [Fact]
    public void Constructor_ForInformational_RecordsWithoutReview()
    {
        var recommendation = new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Informational,
            "rule-based",
            "1",
            0.5m,
            "Informational note.");

        Assert.Equal(RecommendationStatus.Recorded, recommendation.Status);
        Assert.False(recommendation.RequiresHumanReview);
    }

    [Fact]
    public void Constructor_WithConfidenceOutsideRange_ThrowsException()
    {
        var action = () => new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Priority,
            "rule-based",
            "1",
            1.1m,
            "Too confident.");

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_WithSubjectTypeLongerThanTheColumn_ThrowsException()
    {
        var action = () => new Recommendation(
            Guid.NewGuid(),
            new string('A', Recommendation.MaxSubjectTypeLength + 1),
            RecommendationKind.Informational,
            "rule-based",
            "2",
            0.5m,
            "Informational note.");

        var exception = Assert.Throws<ArgumentException>(action);
        Assert.Equal("subjectType", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithBlankExplanation_ThrowsException()
    {
        var action = () => new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Allocation,
            "rule-based",
            "1",
            0.4m,
            " ");

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void ApplyReview_WhenAuthorised_AcceptsRecommendation()
    {
        var recommendation = CreatePriority();
        var review = new HumanReview(
            recommendation.Id,
            Guid.NewGuid(),
            ReviewDecision.Approved,
            reviewerIsAuthorised: true,
            overrideReason: "Coordinator confirmed the priority.");

        recommendation.ApplyReview(review);

        Assert.Equal(RecommendationStatus.Accepted, recommendation.Status);
    }

    [Fact]
    public void ApplyReview_WhenUnauthorised_LeavesRecommendationWaiting()
    {
        var recommendation = CreatePriority();
        var review = new HumanReview(
            recommendation.Id,
            Guid.NewGuid(),
            ReviewDecision.Rejected,
            reviewerIsAuthorised: false);

        var action = () => recommendation.ApplyReview(review);

        Assert.Throws<InvalidOperationException>(action);
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
    }

    [Fact]
    public void ApplyReview_WhenAlreadyReviewed_ThrowsException()
    {
        var recommendation = CreatePriority();
        recommendation.ApplyReview(AuthorisedReview(recommendation.Id, ReviewDecision.Rejected));

        var action = () => recommendation.ApplyReview(
            AuthorisedReview(recommendation.Id, ReviewDecision.Approved));

        Assert.Throws<InvalidOperationException>(action);
        Assert.Equal(RecommendationStatus.Rejected, recommendation.Status);
    }

    [Fact]
    public void ApplyReview_WhenModified_AcceptsWithoutChangingTheScore()
    {
        var recommendation = CreatePriority();
        var score = recommendation.Score;
        var priority = recommendation.Priority;

        recommendation.ApplyReview(AuthorisedReview(recommendation.Id, ReviewDecision.Modified));

        Assert.Equal(RecommendationStatus.Accepted, recommendation.Status);
        Assert.Equal(score, recommendation.Score);
        Assert.Equal(priority, recommendation.Priority);
    }

    [Fact]
    public void ApplyReview_WhenDeferred_LeavesTheRecommendationWaiting()
    {
        var recommendation = CreatePriority();

        recommendation.ApplyReview(AuthorisedReview(recommendation.Id, ReviewDecision.Deferred));

        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
    }

    private static Recommendation CreatePriority()
    {
        return new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Priority,
            "rule-based",
            "2",
            0.75m,
            "Priority follows urgency and the number of people affected.",
            PriorityLevel.High,
            0.7100m);
    }

    private static HumanReview AuthorisedReview(Guid recommendationId, ReviewDecision decision)
    {
        return new HumanReview(
            recommendationId,
            Guid.NewGuid(),
            decision,
            reviewerIsAuthorised: true);
    }
}
