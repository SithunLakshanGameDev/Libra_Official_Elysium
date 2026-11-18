using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Domain;

public sealed class AssistanceRequestMutationTests
{
    [Fact]
    public void TransitionTo_WithAllowedTransition_UpdatesStatusAndReturnsHistory()
    {
        var request = CreateRequest();
        var actorId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        var result = request.TransitionTo(
            AssistanceRequestStatus.UnderReview,
            actorId,
            reason: null,
            occurredAtUtc);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.UnderReview,
            request.Status);
        Assert.Equal(occurredAtUtc, request.UpdatedAtUtc);

        var history = Assert.IsType<
            AssistanceRequestStatusHistory>(
                result.History);

        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.UnderReview,
            history.ToStatus);
        Assert.Equal(actorId, history.ChangedByUserId);
    }

    [Fact]
    public void TransitionTo_WithInvalidTransition_DoesNotChangeRequest()
    {
        var request = CreateRequest();
        var originalUpdatedAtUtc = request.UpdatedAtUtc;

        var result = request.TransitionTo(
            AssistanceRequestStatus.Closed,
            Guid.NewGuid(),
            "Attempted invalid closure.",
            DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Null(result.History);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            request.Status);
        Assert.Equal(
            originalUpdatedAtUtc,
            request.UpdatedAtUtc);
    }

    [Fact]
    public void TransitionTo_WhenReasonIsRequiredWithoutReason_ReturnsFailure()
    {
        var request = CreateRequest();

        var result = request.TransitionTo(
            AssistanceRequestStatus.Cancelled,
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Contains(
            "reason is required",
            result.Error,
            StringComparison.OrdinalIgnoreCase);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            request.Status);
    }

    [Fact]
    public void TransitionTo_ApprovedToAssigned_RequiresAssignmentOperation()
    {
        var request = CreateApprovedRequest();

        var result = request.TransitionTo(
            AssistanceRequestStatus.Assigned,
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Contains(
            "assignment operation",
            result.Error,
            StringComparison.OrdinalIgnoreCase);
        Assert.Null(request.AssignedCoordinatorUserId);
        Assert.Equal(
            AssistanceRequestStatus.Approved,
            request.Status);
    }

    [Fact]
    public void AssignCoordinator_FromApproved_AssignsAndCreatesHistory()
    {
        var request = CreateApprovedRequest();
        var coordinatorId = Guid.NewGuid();
        var actorId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        var result = request.AssignCoordinator(
            coordinatorId,
            actorId,
            "Assigned to medical response.",
            occurredAtUtc);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.Assigned,
            request.Status);
        Assert.Equal(
            coordinatorId,
            request.AssignedCoordinatorUserId);
        Assert.Equal(occurredAtUtc, request.UpdatedAtUtc);

        var history = Assert.IsType<
            AssistanceRequestStatusHistory>(
                result.History);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.Assigned,
            history.ToStatus);
        Assert.Equal(actorId, history.ChangedByUserId);
    }

    [Fact]
    public void AssignCoordinator_FromSubmitted_ReturnsFailure()
    {
        var request = CreateRequest();

        var result = request.AssignCoordinator(
            Guid.NewGuid(),
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Null(result.History);
        Assert.Null(request.AssignedCoordinatorUserId);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            request.Status);
    }

    [Fact]
    public void UnassignCoordinator_FromAssigned_ClearsAssignment()
    {
        var request = CreateAssignedRequest();
        var actorId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        var result = request.UnassignCoordinator(
            actorId,
            "Coordinator is no longer available.",
            occurredAtUtc);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.Approved,
            request.Status);
        Assert.Null(request.AssignedCoordinatorUserId);
        Assert.Equal(occurredAtUtc, request.UpdatedAtUtc);

        var history = Assert.IsType<
            AssistanceRequestStatusHistory>(
                result.History);

        Assert.Equal(
            AssistanceRequestStatus.Assigned,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.Approved,
            history.ToStatus);
    }

    [Fact]
    public void Close_FromFulfilled_SetsClosureDataAndCreatesHistory()
    {
        var request = CreateFulfilledRequest();
        var actorId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        var result = request.Close(
            actorId,
            "Assistance was delivered and verified.",
            occurredAtUtc);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.Closed,
            request.Status);
        Assert.Equal(actorId, request.ClosedByUserId);
        Assert.Equal(occurredAtUtc, request.ClosedAtUtc);
        Assert.Equal(
            "Assistance was delivered and verified.",
            request.ClosureReason);

        var history = Assert.IsType<
            AssistanceRequestStatusHistory>(
                result.History);

        Assert.Equal(
            AssistanceRequestStatus.Fulfilled,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.Closed,
            history.ToStatus);
    }

    [Fact]
    public void Close_FromInProgress_ReturnsFailureWithoutClosureData()
    {
        var request = CreateInProgressRequest();

        var result = request.Close(
            Guid.NewGuid(),
            "Attempted early closure.",
            DateTime.UtcNow);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.InProgress,
            request.Status);
        Assert.Null(request.ClosedByUserId);
        Assert.Null(request.ClosedAtUtc);
        Assert.Null(request.ClosureReason);
    }

    [Fact]
    public void TransitionTo_WithNonUtcTimestamp_ThrowsException()
    {
        var request = CreateRequest();

        var action = () => request.TransitionTo(
            AssistanceRequestStatus.UnderReview,
            Guid.NewGuid(),
            reason: null,
            DateTime.Now);

        Assert.Throws<ArgumentException>(action);
    }

    private static AssistanceRequest CreateRequest()
    {
        return new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-TEST-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medicine is required for affected residents.",
            4);
    }

    private static AssistanceRequest CreateApprovedRequest()
    {
        var request = CreateRequest();

        ApplyTransition(
            request,
            AssistanceRequestStatus.UnderReview);

        ApplyTransition(
            request,
            AssistanceRequestStatus.AwaitingHumanDecision);

        ApplyTransition(
            request,
            AssistanceRequestStatus.Approved);

        return request;
    }

    private static AssistanceRequest CreateAssignedRequest()
    {
        var request = CreateApprovedRequest();

        var result = request.AssignCoordinator(
            Guid.NewGuid(),
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.True(result.IsSuccess);

        return request;
    }

    private static AssistanceRequest CreateInProgressRequest()
    {
        var request = CreateAssignedRequest();

        ApplyTransition(
            request,
            AssistanceRequestStatus.InProgress);

        return request;
    }

    private static AssistanceRequest CreateFulfilledRequest()
    {
        var request = CreateInProgressRequest();

        ApplyTransition(
            request,
            AssistanceRequestStatus.Fulfilled);

        return request;
    }

    private static void ApplyTransition(
        AssistanceRequest request,
        AssistanceRequestStatus targetStatus)
    {
        var result = request.TransitionTo(
            targetStatus,
            Guid.NewGuid(),
            reason: null,
            DateTime.UtcNow);

        Assert.True(
            result.IsSuccess,
            result.Error);
    }
}