using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Domain;

public sealed class AssistanceRequestLifecycleTests
{
    public static TheoryData<
        AssistanceRequestStatus,
        AssistanceRequestStatus,
        bool> PermittedTransitions =>
        new()
        {
            {
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.UnderReview,
                false
            },
            {
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.AwaitingHumanDecision,
                false
            },
            {
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.Rejected,
                true
            },
            {
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Approved,
                false
            },
            {
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Rejected,
                true
            },
            {
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.Approved,
                AssistanceRequestStatus.Assigned,
                false
            },
            {
                AssistanceRequestStatus.Approved,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.InProgress,
                false
            },
            {
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.Approved,
                true
            },
            {
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Fulfilled,
                false
            },
            {
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Assigned,
                true
            },
            {
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Cancelled,
                true
            },
            {
                AssistanceRequestStatus.Fulfilled,
                AssistanceRequestStatus.Closed,
                true
            },
            {
                AssistanceRequestStatus.Fulfilled,
                AssistanceRequestStatus.InProgress,
                true
            }
        };

    [Theory]
    [MemberData(nameof(PermittedTransitions))]
    public void Evaluate_WithPermittedTransition_ReturnsAllowed(
        AssistanceRequestStatus currentStatus,
        AssistanceRequestStatus targetStatus,
        bool reasonRequired)
    {
        var result = AssistanceRequestLifecycle.Evaluate(
            currentStatus,
            targetStatus);

        Assert.True(result.IsAllowed);
        Assert.Equal(
            reasonRequired,
            result.ReasonRequired);
        Assert.Null(result.Error);
    }

    public static TheoryData<
        AssistanceRequestStatus,
        AssistanceRequestStatus> InvalidTransitions =>
        new()
        {
            {
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.Closed
            },
            {
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.Approved
            },
            {
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.Approved
            },
            {
                AssistanceRequestStatus.Rejected,
                AssistanceRequestStatus.UnderReview
            },
            {
                AssistanceRequestStatus.Cancelled,
                AssistanceRequestStatus.Submitted
            },
            {
                AssistanceRequestStatus.Closed,
                AssistanceRequestStatus.InProgress
            }
        };

    [Theory]
    [MemberData(nameof(InvalidTransitions))]
    public void Evaluate_WithInvalidTransition_ReturnsRejected(
        AssistanceRequestStatus currentStatus,
        AssistanceRequestStatus targetStatus)
    {
        var result = AssistanceRequestLifecycle.Evaluate(
            currentStatus,
            targetStatus);

        Assert.False(result.IsAllowed);
        Assert.False(result.ReasonRequired);
        Assert.NotNull(result.Error);
        Assert.Contains(
            currentStatus.ToString(),
            result.Error);
        Assert.Contains(
            targetStatus.ToString(),
            result.Error);
    }

    [Theory]
    [InlineData(AssistanceRequestStatus.Rejected)]
    [InlineData(AssistanceRequestStatus.Closed)]
    [InlineData(AssistanceRequestStatus.Cancelled)]
    public void IsTerminal_WithTerminalState_ReturnsTrue(
        AssistanceRequestStatus status)
    {
        Assert.True(
            AssistanceRequestLifecycle.IsTerminal(status));
    }

    [Theory]
    [InlineData(AssistanceRequestStatus.Submitted)]
    [InlineData(AssistanceRequestStatus.UnderReview)]
    [InlineData(
        AssistanceRequestStatus.AwaitingHumanDecision)]
    [InlineData(AssistanceRequestStatus.Approved)]
    [InlineData(AssistanceRequestStatus.Assigned)]
    [InlineData(AssistanceRequestStatus.InProgress)]
    [InlineData(AssistanceRequestStatus.Fulfilled)]
    public void IsTerminal_WithActiveState_ReturnsFalse(
        AssistanceRequestStatus status)
    {
        Assert.False(
            AssistanceRequestLifecycle.IsTerminal(status));
    }
}