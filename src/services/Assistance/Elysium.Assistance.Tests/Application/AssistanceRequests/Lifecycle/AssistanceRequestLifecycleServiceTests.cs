using System.Reflection;
using Elysium.Assistance.Application.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Lifecycle;

public sealed class AssistanceRequestLifecycleServiceTests
{
    private const string ValidRowVersion =
        "AAAAAAAAAAE=";

    [Fact]
    public async Task AssignAsync_FromApproved_AssignsAndPersistsHistory()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Approved);
        var actorId = Guid.NewGuid();
        var coordinatorId = Guid.NewGuid();

        SetRowVersion(request, Convert.FromBase64String(
            ValidRowVersion));

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new AssignAssistanceRequestRequest(
            coordinatorId,
            "Assigned to emergency coordinator.",
            ValidRowVersion);

        var result = await service.AssignAsync(
            request.Id,
            command,
            actorId,
            ReadAllAccess(actorId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);
        Assert.Equal(
            AssistanceRequestStatus.Assigned.ToString(),
            result.Response.Status);
        Assert.Equal(
            coordinatorId,
            result.Response.AssignedCoordinatorUserId);

        var history = Assert.Single(repository.History);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.Assigned,
            history.ToStatus);
        Assert.Equal(actorId, history.ChangedByUserId);

        Assert.Equal(
            Convert.FromBase64String(ValidRowVersion),
            repository.OriginalRowVersion);
    }

    [Fact]
    public async Task AssignAsync_FromSubmitted_ReturnsInvalidOperation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Submitted);
        var actorId = Guid.NewGuid();

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
            null,
            ValidRowVersion);

        var result = await service.AssignAsync(
            request.Id,
            command,
            actorId,
            ReadAllAccess(actorId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestLifecycleFailure.InvalidOperation,
            result.Failure);
        Assert.Empty(repository.History);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            request.Status);
    }

    [Fact]
    public async Task AssignAsync_WhenCallerIsOutsideScope_ReturnsNotFound()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Approved);
        var actorId = Guid.NewGuid();

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
            null,
            ValidRowVersion);

        var result = await service.AssignAsync(
            request.Id,
            command,
            actorId,
            OwnerOnlyAccess(actorId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestLifecycleFailure.NotFound,
            result.Failure);
        Assert.Empty(repository.History);
    }

    [Fact]
    public async Task UnassignAsync_FromAssigned_UnassignsAndPersistsHistory()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Assigned);
        var actorId = Guid.NewGuid();

        SetRowVersion(request, Convert.FromBase64String(
            ValidRowVersion));

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new UnassignAssistanceRequestRequest(
            "Coordinator is unavailable.",
            ValidRowVersion);

        var result = await service.UnassignAsync(
            request.Id,
            command,
            actorId,
            ReadAllAccess(actorId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.Approved.ToString(),
            result.Response!.Status);
        Assert.Null(
            result.Response.AssignedCoordinatorUserId);
        Assert.Single(repository.History);
    }

    [Fact]
    public async Task TransitionAsync_WithValidTransition_UpdatesStatus()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Submitted);
        var actorId = request.RequesterUserId;

        SetRowVersion(request, Convert.FromBase64String(
            ValidRowVersion));

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command =
            new TransitionAssistanceRequestRequest(
                "UnderReview",
                null,
                ValidRowVersion);

        var result = await service.TransitionAsync(
            request.Id,
            command,
            actorId,
            OwnerOnlyAccess(actorId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.UnderReview.ToString(),
            result.Response!.Status);
        Assert.Single(repository.History);
    }

    [Fact]
    public async Task TransitionAsync_WithInvalidTransition_ReturnsInvalidOperation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Submitted);
        var actorId = request.RequesterUserId;

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command =
            new TransitionAssistanceRequestRequest(
                "Closed",
                "Attempted invalid closure.",
                ValidRowVersion);

        var result = await service.TransitionAsync(
            request.Id,
            command,
            actorId,
            OwnerOnlyAccess(actorId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestLifecycleFailure.InvalidOperation,
            result.Failure);
        Assert.Empty(repository.History);
    }

    [Fact]
    public async Task CloseAsync_FromFulfilled_ClosesAndPersistsHistory()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Fulfilled);
        var actorId = Guid.NewGuid();

        SetRowVersion(request, Convert.FromBase64String(
            ValidRowVersion));

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new CloseAssistanceRequestRequest(
            "Assistance delivery was verified.",
            ValidRowVersion);

        var result = await service.CloseAsync(
            request.Id,
            command,
            actorId,
            ReadAllAccess(actorId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestStatus.Closed.ToString(),
            result.Response!.Status);
        Assert.Equal(actorId, result.Response.ClosedByUserId);
        Assert.NotNull(result.Response.ClosedAtUtc);
        Assert.Equal(
            "Assistance delivery was verified.",
            result.Response.ClosureReason);
        Assert.Single(repository.History);
    }

    [Fact]
    public async Task AssignAsync_WhenSaveConflicts_ReturnsConcurrencyConflict()
    {
        var repository =
            new FakeAssistanceRequestRepository
            {
                ThrowConcurrencyConflict = true
            };

        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Approved);
        var actorId = Guid.NewGuid();

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
            null,
            ValidRowVersion);

        var result = await service.AssignAsync(
            request.Id,
            command,
            actorId,
            ReadAllAccess(actorId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestLifecycleFailure
                .ConcurrencyConflict,
            result.Failure);
        Assert.Contains(
            "Reload",
            result.Error,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TransitionAsync_WithInvalidBase64_ReturnsInvalidOperation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var request = CreateRequestInStatus(
            AssistanceRequestStatus.Submitted);
        var actorId = request.RequesterUserId;

        repository.Requests.Add(request);

        var service =
            new AssistanceRequestLifecycleService(repository);

        var command =
            new TransitionAssistanceRequestRequest(
                "UnderReview",
                null,
                "not-base64");

        var result = await service.TransitionAsync(
            request.Id,
            command,
            actorId,
            OwnerOnlyAccess(actorId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestLifecycleFailure.InvalidOperation,
            result.Failure);
        Assert.Empty(repository.History);
    }

    private static AssistanceRequest
        CreateRequestInStatus(
            AssistanceRequestStatus targetStatus)
    {
        var request = new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-LIFECYCLE-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medicine is required for affected residents.",
            4);

        if (targetStatus == AssistanceRequestStatus.Submitted)
        {
            return request;
        }

        ApplyTransition(
            request,
            AssistanceRequestStatus.UnderReview);

        if (targetStatus == AssistanceRequestStatus.UnderReview)
        {
            return request;
        }

        ApplyTransition(
            request,
            AssistanceRequestStatus.AwaitingHumanDecision);

        if (targetStatus ==
            AssistanceRequestStatus.AwaitingHumanDecision)
        {
            return request;
        }

        ApplyTransition(
            request,
            AssistanceRequestStatus.Approved);

        if (targetStatus == AssistanceRequestStatus.Approved)
        {
            return request;
        }

        var assignment = request.AssignCoordinator(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            DateTime.UtcNow);

        Assert.True(
            assignment.IsSuccess,
            assignment.Error);

        if (targetStatus == AssistanceRequestStatus.Assigned)
        {
            return request;
        }

        ApplyTransition(
            request,
            AssistanceRequestStatus.InProgress);

        if (targetStatus == AssistanceRequestStatus.InProgress)
        {
            return request;
        }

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
            null,
            DateTime.UtcNow);

        Assert.True(result.IsSuccess, result.Error);
    }

    private static AssistanceRequestAccessContext
        OwnerOnlyAccess(Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    private static AssistanceRequestAccessContext
        ReadAllAccess(Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: true,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    private static void SetRowVersion(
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
}