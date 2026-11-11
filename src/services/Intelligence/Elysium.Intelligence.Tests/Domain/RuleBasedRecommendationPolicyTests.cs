using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Tests.Domain;

public sealed class RuleBasedRecommendationPolicyTests
{
    private static readonly Guid SubjectId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    [Theory]
    [InlineData(
        100,
        500,
        "1.0000",
        PriorityLevel.Critical,
        "Priority Critical. Material factors: urgency 100 (weight 0.70), people affected 500 (weight 0.30). Score 1.0000. Confidence 0.9000.")]
    [InlineData(
        80,
        250,
        "0.7100",
        PriorityLevel.High,
        "Priority High. Material factors: urgency 80 (weight 0.70), people affected 250 (weight 0.30). Score 0.7100. Confidence 0.9000.")]
    [InlineData(
        40,
        50,
        "0.3100",
        PriorityLevel.Medium,
        "Priority Medium. Material factors: urgency 40 (weight 0.70), people affected 50 (weight 0.30). Score 0.3100. Confidence 0.9000.")]
    [InlineData(
        10,
        0,
        "0.0700",
        PriorityLevel.Low,
        "Priority Low. Material factors: urgency 10 (weight 0.70), people affected 0 (weight 0.30). Score 0.0700. Confidence 0.9000.")]
    public void Create_ForPriority_AssignsTheExpectedBand(
        int urgency,
        int peopleAffected,
        string score,
        PriorityLevel priority,
        string explanation)
    {
        var recommendation = CreatePriority(urgency, peopleAffected);

        Assert.Equal(decimal.Parse(score), recommendation.Score);
        Assert.Equal(priority, recommendation.Priority);
        Assert.Equal(RuleBasedRecommendationPolicy.CompleteInputConfidence, recommendation.Confidence);
        Assert.Equal(explanation, recommendation.Explanation);
        Assert.Equal(RuleBasedRecommendationPolicy.ProviderName, recommendation.ProviderName);
        Assert.Equal(RuleBasedRecommendationPolicy.ProviderVersion, recommendation.ProviderVersion);
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
        Assert.InRange(recommendation.Confidence, 0m, 1m);
    }

    [Fact]
    public void Create_WithTheSameInputs_ReturnsTheSameAdviceAndANewId()
    {
        var first = CreatePriority(urgency: 80, peopleAffected: 250);
        var second = CreatePriority(urgency: 80, peopleAffected: 250);

        Assert.Equal(PriorityLevel.High, first.Priority);
        Assert.Equal(0.7100m, first.Score);
        Assert.Equal(first.Priority, second.Priority);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.Confidence, second.Confidence);
        Assert.Equal(first.Explanation, second.Explanation);
        Assert.Equal("2", first.ProviderVersion);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Create_WhenPeopleAffectedExceedsCap_UsesTheCappedScore()
    {
        var capped = CreatePriority(urgency: 0, peopleAffected: 500);
        var aboveCap = CreatePriority(urgency: 0, peopleAffected: 5000);

        Assert.Equal(0.3000m, capped.Score);
        Assert.Equal(capped.Score, aboveCap.Score);
        Assert.Equal(PriorityLevel.Medium, capped.Priority);
        Assert.Equal(aboveCap.Priority, capped.Priority);
        Assert.Equal(RuleBasedRecommendationPolicy.CompleteInputConfidence, capped.Confidence);
        Assert.Contains("people affected 500 (weight 0.30)", capped.Explanation, StringComparison.Ordinal);
        Assert.Contains("people affected 5000 (weight 0.30, cap 500)", aboveCap.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_WhenUrgencyIsOmitted_RenormalizesAndLowersConfidence()
    {
        var recommendation = RuleBasedRecommendationPolicy.Create(
            SubjectId,
            "AssistanceRequest",
            RecommendationKind.Priority,
            urgency: null,
            peopleAffected: 500,
            coverageRatio: null);

        Assert.Equal(PriorityLevel.Critical, recommendation.Priority);
        Assert.Equal(1.0000m, recommendation.Score);
        Assert.Equal(RuleBasedRecommendationPolicy.PartialInputConfidence, recommendation.Confidence);
        Assert.Equal(
            "Priority Critical. Material factors: people affected 500 (weight 0.30). Omitted factors: urgency. Score 1.0000. Confidence 0.5500.",
            recommendation.Explanation);
    }

    [Fact]
    public void Create_WhenBothPriorityFactorsAreOmitted_ReturnsLowWithMinimumConfidence()
    {
        var recommendation = RuleBasedRecommendationPolicy.Create(
            SubjectId,
            "AssistanceRequest",
            RecommendationKind.Priority,
            urgency: null,
            peopleAffected: null,
            coverageRatio: null);

        Assert.Equal(PriorityLevel.Low, recommendation.Priority);
        Assert.Equal(0.0000m, recommendation.Score);
        Assert.Equal(RuleBasedRecommendationPolicy.MissingInputConfidence, recommendation.Confidence);
        Assert.Contains("Omitted factors: urgency, people affected.", recommendation.Explanation, StringComparison.Ordinal);
        Assert.Contains("Material factors: none.", recommendation.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_ForAllocation_UsesCoverageRatio()
    {
        var recommendation = RuleBasedRecommendationPolicy.Create(
            SubjectId,
            "Allocation",
            RecommendationKind.Allocation,
            urgency: 10,
            peopleAffected: 10,
            coverageRatio: 1m);

        Assert.Equal(0.9000m, recommendation.Confidence);
        Assert.Equal(
            "Allocation recommendation based on coverage ratio 1. Confidence 0.9000.",
            recommendation.Explanation);
        Assert.Equal(RuleBasedRecommendationPolicy.ProviderVersion, recommendation.ProviderVersion);
        Assert.Null(recommendation.Priority);
        Assert.Null(recommendation.Score);
        Assert.True(recommendation.RequiresHumanReview);
    }

    [Fact]
    public void Create_WithUrgencyOutsideRange_ThrowsException()
    {
        var action = () => CreatePriority(urgency: 101, peopleAffected: 1);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Create_WithNegativePeopleAffected_ThrowsException()
    {
        var action = () => CreatePriority(urgency: 10, peopleAffected: -1);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Create_WithCoverageRatioOutsideRange_ThrowsException()
    {
        var action = () => RuleBasedRecommendationPolicy.Create(
            SubjectId,
            "AssistanceRequest",
            RecommendationKind.Priority,
            urgency: 10,
            peopleAffected: 10,
            coverageRatio: 1.1m);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    private static Recommendation CreatePriority(int urgency, int peopleAffected)
    {
        return RuleBasedRecommendationPolicy.Create(
            SubjectId,
            "AssistanceRequest",
            RecommendationKind.Priority,
            urgency,
            peopleAffected,
            coverageRatio: 0.5m);
    }
}
