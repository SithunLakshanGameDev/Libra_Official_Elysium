using Elysium.Assistance.Application.AssistanceRequests.Escalations;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Escalations;

public sealed class AssistanceRequestEscalationServiceTests
{
    [Fact]
    public async Task CreateAsync_EligibleRequest_CreatesHighEscalation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.UnderReview);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                "High",
                "The request requires supervisory review.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);
        Assert.Equal(
            "High",
            result.Response.Priority);
        Assert.Equal(
            assistanceRequest.Id,
            result.Response.AssistanceRequestId);
        Assert.Equal(
            actorUserId,
            result.Response.EscalatedByUserId);
        Assert.False(result.Response.IsResolved);

        var savedEscalation =
            Assert.Single(repository.Escalations);

        Assert.Equal(
            EscalationPriority.High,
            savedEscalation.Priority);
    }

    [Theory]
    [InlineData("critical")]
    [InlineData("CRITICAL")]
    [InlineData("Critical")]
    public async Task CreateAsync_CriticalPriority_IsCaseInsensitive(
        string priority)
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                priority,
                "Immediate supervisory intervention is required.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(
            "Critical",
            result.Response!.Priority);
    }

    [Fact]
    public async Task CreateAsync_IneligibleRequestStatus_ReturnsInvalidOperation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.Submitted);
        var actorUserId = assistanceRequest.RequesterUserId;

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                "High",
                "Attempted escalation before review.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            OwnerAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.InvalidOperation,
            result.Failure);
        Assert.Empty(repository.Escalations);
    }

    [Fact]
    public async Task CreateAsync_OutOfScopeCaller_ReturnsNotFound()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.UnderReview);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                "High",
                "The request requires supervisory review.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            OwnerAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.NotFound,
            result.Failure);
        Assert.Empty(repository.Escalations);
    }

    [Fact]
    public async Task CreateAsync_ExistingOpenEscalation_ReturnsConflict()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.UnderReview);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        repository.Escalations.Add(
            CreateEscalation(
                assistanceRequest.Id,
                DateTime.UtcNow.AddMinutes(-10)));

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                "Critical",
                "Another open escalation was attempted.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.Conflict,
            result.Failure);
        Assert.Single(repository.Escalations);
    }

    [Fact]
    public async Task CreateAsync_UniqueIndexRace_ReturnsConflict()
    {
        var repository = new FakeAssistanceRequestRepository
        {
            ThrowOpenEscalationConflict = true
        };

        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.UnderReview);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new CreateAssistanceRequestEscalationRequest(
                "High",
                "A concurrent escalation was attempted.");

        var result = await service.CreateAsync(
            assistanceRequest.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.Conflict,
            result.Failure);
    }

    [Fact]
    public async Task ResolveAsync_OpenEscalation_ResolvesSuccessfully()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);
        var actorUserId = Guid.NewGuid();

        var escalation = CreateEscalation(
            assistanceRequest.Id,
            DateTime.UtcNow.AddMinutes(-10));

        repository.Requests.Add(assistanceRequest);
        repository.Escalations.Add(escalation);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new ResolveAssistanceRequestEscalationRequest(
                "Additional resources were assigned.");

        var result = await service.ResolveAsync(
            assistanceRequest.Id,
            escalation.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Response!.IsResolved);
        Assert.Equal(
            actorUserId,
            result.Response.ResolvedByUserId);
        Assert.NotNull(result.Response.ResolvedAtUtc);
        Assert.Equal(
            "Additional resources were assigned.",
            result.Response.Resolution);
    }

    [Fact]
    public async Task ResolveAsync_AlreadyResolvedEscalation_ReturnsInvalidOperation()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);
        var actorUserId = Guid.NewGuid();

        var escalatedAtUtc =
            DateTime.UtcNow.AddMinutes(-20);

        var escalation = CreateEscalation(
            assistanceRequest.Id,
            escalatedAtUtc);

        escalation.Resolve(
            Guid.NewGuid(),
            "The original escalation was resolved.",
            escalatedAtUtc.AddMinutes(5));

        repository.Requests.Add(assistanceRequest);
        repository.Escalations.Add(escalation);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new ResolveAssistanceRequestEscalationRequest(
                "Attempted second resolution.");

        var result = await service.ResolveAsync(
            assistanceRequest.Id,
            escalation.Id,
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.InvalidOperation,
            result.Failure);
    }

    [Fact]
    public async Task ResolveAsync_MissingEscalation_ReturnsNotFound()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);
        var actorUserId = Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var request =
            new ResolveAssistanceRequestEscalationRequest(
                "The escalation was resolved.");

        var result = await service.ResolveAsync(
            assistanceRequest.Id,
            Guid.NewGuid(),
            request,
            actorUserId,
            ReadAllAccess(actorUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            AssistanceRequestEscalationFailure.NotFound,
            result.Failure);
    }

    [Fact]
    public async Task ListAsync_ReturnsEscalationsOrderedByTime()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);

        repository.Requests.Add(assistanceRequest);

        var later = CreateEscalation(
            assistanceRequest.Id,
            DateTime.UtcNow);

        var earlier = CreateEscalation(
            assistanceRequest.Id,
            DateTime.UtcNow.AddMinutes(-30));

        repository.Escalations.Add(later);
        repository.Escalations.Add(earlier);

        var service =
            new AssistanceRequestEscalationService(repository);

        var result = await service.ListAsync(
            assistanceRequest.Id,
            OwnerAccess(
                assistanceRequest.RequesterUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Items);
        Assert.Equal(2, result.Items.Count);

        var items = result.Items.ToArray();

        Assert.Equal(
            earlier.Id,
            items[0].Id);
        Assert.Equal(
            later.Id,
            items[1].Id);
        Assert.True(
            items[0].EscalatedAtUtc
            <= items[1].EscalatedAtUtc);
    }

    [Fact]
    public async Task ListAsync_InaccessibleRequest_ReturnsNotFound()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.InProgress);

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var result = await service.ListAsync(
            assistanceRequest.Id,
            OwnerAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsNotFound);
        Assert.Null(result.Items);
    }

    [Fact]
    public async Task ListAsync_NoEscalations_ReturnsEmptyCollection()
    {
        var repository = new FakeAssistanceRequestRepository();
        var assistanceRequest = CreateRequestInStatus(
            AssistanceRequestStatus.UnderReview);

        repository.Requests.Add(assistanceRequest);

        var service =
            new AssistanceRequestEscalationService(repository);

        var result = await service.ListAsync(
            assistanceRequest.Id,
            OwnerAccess(
                assistanceRequest.RequesterUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Items);
        Assert.Empty(result.Items);
    }

    private static AssistanceRequest CreateRequestInStatus(
        AssistanceRequestStatus targetStatus)
    {
        var request = new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-ESC-{Guid.NewGuid():N}",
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

        if (targetStatus ==
            AssistanceRequestStatus.UnderReview)
        {
            return request;
        }

        ApplyTransition(
            request,
            AssistanceRequestStatus
                .AwaitingHumanDecision);

        if (targetStatus ==
            AssistanceRequestStatus
                .AwaitingHumanDecision)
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
            reason: null,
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

        if (targetStatus ==
            AssistanceRequestStatus.InProgress)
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
            reason: null,
            DateTime.UtcNow);

        Assert.True(result.IsSuccess, result.Error);
    }

    private static AssistanceRequestEscalation
        CreateEscalation(
            Guid requestId,
            DateTime escalatedAtUtc)
    {
        return new AssistanceRequestEscalation(
            requestId,
            EscalationPriority.High,
            "The request requires supervisory review.",
            Guid.NewGuid(),
            escalatedAtUtc);
    }

    private static AssistanceRequestAccessContext
        OwnerAccess(Guid userId)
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
}