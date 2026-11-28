using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Domain.AssistanceRequests;
using System.Reflection;
using Xunit;

namespace Elysium.Assistance.Tests;

/// <summary>Builders shared by the Domain and Application tests.</summary>
internal static class TestHelpers
{
    public static AssistanceRequestAccessContext OwnerOnlyAccess(
        Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    public static AssistanceRequestAccessContext ReadAllAccess(
        Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: true,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    public static void ApplyTransition(
        AssistanceRequest request,
        AssistanceRequestStatus targetStatus)
    {
        var result = request.TransitionTo(
            targetStatus,
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.True(result.IsSuccess, result.Error);
    }

    public static void SetRowVersion(
        AssistanceRequest request,
        byte[] value)
    {
        var property = typeof(AssistanceRequest)
            .GetProperty(
                nameof(AssistanceRequest.RowVersion),
                BindingFlags.Instance
                | BindingFlags.Public
                | BindingFlags.NonPublic);

        Assert.NotNull(property);

        property.SetValue(request, value);
    }

    private static readonly AssistanceRequestStatus[] StatusLadder =
    [
        AssistanceRequestStatus.UnderReview,
        AssistanceRequestStatus.AwaitingHumanDecision,
        AssistanceRequestStatus.Approved,
        AssistanceRequestStatus.Assigned,
        AssistanceRequestStatus.InProgress,
        AssistanceRequestStatus.Fulfilled
    ];

    /// <summary>
    /// Builds a request and walks it up the normal lifecycle until it
    /// reaches the target status. Targets outside the ladder end at
    /// Fulfilled.
    /// </summary>
    public static AssistanceRequest CreateRequestInStatus(
        AssistanceRequestStatus targetStatus)
    {
        var request = new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medicine is required for affected residents.",
            4);

        if (targetStatus == AssistanceRequestStatus.Submitted)
        {
            return request;
        }

        foreach (var step in StatusLadder)
        {
            if (step == AssistanceRequestStatus.Assigned)
            {
                var assignment = request.AssignCoordinator(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    reason: null,
                    DateTime.UtcNow);

                Assert.True(assignment.IsSuccess, assignment.Error);
            }
            else
            {
                ApplyTransition(request, step);
            }

            if (step == targetStatus)
            {
                return request;
            }
        }

        return request;
    }
}
