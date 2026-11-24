using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Infrastructure.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class RequestHistoryServiceTests
{
    [Fact]
    public async Task GetHistoryAsync_ForOwner_ReturnsOrderedHistory()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var request = CreateRequest();
        repository.Requests.Add(request);

        var later = DateTime.UtcNow;
        var earlier = later.AddMinutes(-5);

        repository.History.Add(
            CreateHistory(
                request.Id,
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus
                    .AwaitingHumanDecision,
                later));

        repository.History.Add(
            CreateHistory(
                request.Id,
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.UnderReview,
                earlier));

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            request.Id,
            OwnerAccess(request.RequesterUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Items);
        Assert.Equal(2, result.Items.Count);

        var items = result.Items.ToArray();

        Assert.Equal(
            "UnderReview",
            items[0].ToStatus);

        Assert.Equal(
            "AwaitingHumanDecision",
            items[1].ToStatus);

        Assert.True(
            items[0].ChangedAtUtc
            <= items[1].ChangedAtUtc);
    }

    [Fact]
    public async Task GetHistoryAsync_ForReadAllCaller_ReturnsHistory()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var request = CreateRequest();
        repository.Requests.Add(request);

        repository.History.Add(
            CreateHistory(
                request.Id,
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.UnderReview,
                DateTime.UtcNow));

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            request.Id,
            ReadAllAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Items!);
    }

    [Fact]
    public async Task GetHistoryAsync_ForCrisisScopedCaller_ReturnsHistory()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var request = CreateRequest();
        repository.Requests.Add(request);

        repository.History.Add(
            CreateHistory(
                request.Id,
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.UnderReview,
                DateTime.UtcNow));

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            request.Id,
            CrisisAccess(
                Guid.NewGuid(),
                request.CrisisId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Items!);
    }

    [Fact]
    public async Task GetHistoryAsync_ForOutOfScopeCaller_ReturnsNotFound()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var request = CreateRequest();
        repository.Requests.Add(request);

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            request.Id,
            OwnerAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            RequestHistoryFailure.NotFound,
            result.Failure);
        Assert.Null(result.Items);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenRequestIsMissing_ReturnsNotFound()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            Guid.NewGuid(),
            OwnerAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            RequestHistoryFailure.NotFound,
            result.Failure);
    }

    [Fact]
    public async Task GetHistoryAsync_WithNoHistory_ReturnsEmptyCollection()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var request = CreateRequest();
        repository.Requests.Add(request);

        var service = CreateService(repository);

        var result = await service.GetHistoryAsync(
            request.Id,
            OwnerAccess(request.RequesterUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Items);
        Assert.Empty(result.Items);
    }

    private static AssistanceRequestService CreateService(
    FakeAssistanceRequestRepository repository)
    {
        return new AssistanceRequestService(
            repository,
            NullLogger<AssistanceRequestService>.Instance,
            new SystemTextJsonIntegrationEventSerializer());
    }

    private static AssistanceRequest CreateRequest()
    {
        return new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-HISTORY-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medicine is required for affected residents.",
            4);
    }

    private static AssistanceRequestStatusHistory CreateHistory(
    Guid requestId,
    AssistanceRequestStatus fromStatus,
    AssistanceRequestStatus toStatus,
    DateTime changedAtUtc)
    {
        var history = new AssistanceRequestStatusHistory(
            requestId,
            fromStatus,
            toStatus,
            Guid.NewGuid(),
            "Lifecycle test.");

        SetChangedAtUtc(history, changedAtUtc);

        return history;
    }
    private static void SetChangedAtUtc(
    AssistanceRequestStatusHistory history,
    DateTime changedAtUtc)
    {
        var property = typeof(AssistanceRequestStatusHistory)
            .GetProperty(
                nameof(
                    AssistanceRequestStatusHistory.ChangedAtUtc),
                BindingFlags.Instance
                | BindingFlags.Public
                | BindingFlags.NonPublic);

        Assert.NotNull(property);

        property.SetValue(history, changedAtUtc);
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

    private static AssistanceRequestAccessContext
        CrisisAccess(
            Guid userId,
            Guid crisisId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid> { crisisId },
            new HashSet<Guid>());
    }
}