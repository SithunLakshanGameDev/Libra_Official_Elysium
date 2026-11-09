using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Tests.Domain;

public sealed class RuleBasedRecommendationPolicyTests
{
    private static readonly Guid SubjectId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    [Fact]
    public void Create_WithTheSameInputs_ReturnsTheSameAdviceAndANewId()
    {
        var first = CreatePriority(urgency: 50, peopleAffected: 250);
        var second = CreatePriority(urgency: 50, peopleAffected: 250);

        Assert.Equal(0.7000m, first.Confidence);
        Assert.Equal(first.Confidence, second.Confidence);
        Assert.Equal(first.Explanation, second.Explanation);
        Assert.Equal(RuleBasedRecommendationPolicy.ProviderName, first.ProviderName);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(RecommendationStatus.AwaitingReview, first.Status);
    }

    [Fact]
    public void Create_WhenPeopleAffectedExceedsCap_UsesTheSameConfidence()
    {
        var capped = CreatePriority(urgency: 0, peopleAffected: 500);
        var aboveCap = CreatePriority(urgency: 0, peopleAffected: 5000);

        Assert.Equal(0.5500m, capped.Confidence);
        Assert.Equal(capped.Confidence, aboveCap.Confidence);
        Assert.Contains("500 people affected", capped.Explanation, StringComparison.Ordinal);
        Assert.Contains("5000 people affected", aboveCap.Explanation, StringComparison.Ordinal);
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
        Assert.True(recommendation.RequiresHumanReview);
    }

    [Fact]
    public void Create_WithUrgencyOutsideRange_ThrowsException()
    {
        var action = () => CreatePriority(urgency: 101, peopleAffected: 1);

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
