using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Infrastructure.IntegrationEvents;
using System.Reflection;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.AiReviews;

public sealed class AssistanceRequestAiReviewServiceTests
{
    private const string IntelligenceRowVersion =
        "AAAAAAAAAAE=";

    private const string AssistanceRowVersion =
        "AAAAAAAAAAI=";

    private const string DifferentIntelligenceRowVersion =
        "AAAAAAAAAAM=";

    private static readonly Guid CorrelationId =
    Guid.Parse(
        "d3f22263-d472-46a9-95f7-9a2dde56e14a");

    private static readonly Guid SourceMessageId =
        Guid.Parse(
            "a88d6f0f-6310-47dd-8573-8e3685919d76");

    [Fact]
    public async Task CaptureAsync_ValidRecommendation_CapturesSnapshot()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var assistanceRequest = CreateRequest();

        repository.Requests.Add(assistanceRequest);

        var service = CreateService(repository);

        var intelligenceRecommendationId =
            Guid.NewGuid();

        var request =
            CreateCaptureRequest(
                intelligenceRecommendationId);

        var result = await service.CaptureAsync(
            assistanceRequest.Id,
            request,
            OwnerAccess(
                assistanceRequest.RequesterUserId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(
            assistanceRequest.Id,
            result.Response.AssistanceRequestId);

        Assert.Equal(
            intelligenceRecommendationId,
            result.Response.IntelligenceRecommendationId);

        Assert.Equal(
            IntelligenceRowVersion,
            result.Response.IntelligenceRowVersion);

        Assert.Equal(
            "AssistanceRequest",
            result.Response.SubjectType);

        Assert.Equal(
            "MedicalPriority",
            result.Response.RecommendationKind);

        Assert.Equal(
            "RuleBasedProvider",
            result.Response.ProviderName);

        Assert.Equal(
            "1.0",
            result.Response.ProviderVersion);

        Assert.Equal(
            CorrelationId,
            result.Response.CorrelationId);

        var saved =
            Assert.Single(repository.AiRecommendations);

        Assert.Equal(
            intelligenceRecommendationId,
            saved.IntelligenceRecommendationId);
    }

    [Fact]
    public async Task CaptureAsync_DuplicateRecommendation_ReturnsConflict()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var assistanceRequest = CreateRequest();

        var intelligenceRecommendationId =
            Guid.NewGuid();

        repository.Requests.Add(assistanceRequest);

        repository.AiRecommendations.Add(
            CreateRecommendation(
                assistanceRequest.Id,
                intelligenceRecommendationId));

        var service = CreateService(repository);

        var result = await service.CaptureAsync(
            assistanceRequest.Id,
            CreateCaptureRequest(
                intelligenceRecommendationId),
            OwnerAccess(
                assistanceRequest.RequesterUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AiRecommendationCaptureFailure.Conflict,
            result.Failure);

        Assert.Contains(
            "already",
            result.Error!,
            StringComparison.OrdinalIgnoreCase);

        Assert.Single(repository.AiRecommendations);
    }

    [Fact]
    public async Task CaptureAsync_UniqueIndexRace_ReturnsConflict()
    {
        var repository =
            new FakeAssistanceRequestRepository
            {
                ThrowAiRecommendationConflict = true
            };

        var assistanceRequest = CreateRequest();

        repository.Requests.Add(assistanceRequest);

        var service = CreateService(repository);

        var result = await service.CaptureAsync(
            assistanceRequest.Id,
            CreateCaptureRequest(Guid.NewGuid()),
            OwnerAccess(
                assistanceRequest.RequesterUserId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AiRecommendationCaptureFailure.Conflict,
            result.Failure);
    }

    [Fact]
    public async Task CaptureAsync_OutOfScopeCaller_ReturnsNotFound()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var assistanceRequest = CreateRequest();

        repository.Requests.Add(assistanceRequest);

        var service = CreateService(repository);

        var result = await service.CaptureAsync(
            assistanceRequest.Id,
            CreateCaptureRequest(Guid.NewGuid()),
            OwnerAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AiRecommendationCaptureFailure.NotFound,
            result.Failure);

        Assert.Empty(repository.AiRecommendations);
    }

    [Fact]
    public async Task SubmitReviewAsync_OutsideAwaitingHumanDecision_ReturnsInvalidOperation()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var assistanceRequest = CreateRequest();

        SetRequestRowVersion(
            assistanceRequest,
            AssistanceRowVersion);

        var recommendation =
            CreateRecommendation(
                assistanceRequest.Id,
                Guid.NewGuid());

        repository.Requests.Add(assistanceRequest);
        repository.AiRecommendations.Add(
            recommendation);

        var service = CreateService(repository);

        var reviewerId = Guid.NewGuid();

        var result = await service.SubmitReviewAsync(
            assistanceRequest.Id,
            CreateApprovedReviewRequest(
                recommendation
                    .IntelligenceRecommendationId),
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AssistanceRequestAiReviewFailure
                .InvalidOperation,
            result.Failure);

        Assert.Empty(repository.AiReviews);
        Assert.Empty(repository.History);

        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            assistanceRequest.Status);

        Assert.Empty( repository.OutboxMessages);
    }

    [Fact]
    public async Task SubmitReviewAsync_Approved_TransitionsRequestAndAddsHistory()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            CreateApprovedReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId),
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(
            "Approved",
            result.Response.Decision);

        Assert.True(result.Response.IsFinalDecision);
        Assert.False(result.Response.WasOverridden);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            context.Request.Status);

        var review =
            Assert.Single(context.Repository.AiReviews);

        Assert.Equal(
            AiReviewDecision.Approved,
            review.Decision);

        Assert.Equal(1, review.ReviewSequence);
        Assert.Equal(reviewerId, review.ReviewerUserId);

        var history =
            Assert.Single(context.Repository.History);

        Assert.Equal(
            AssistanceRequestStatus
                .AwaitingHumanDecision,
            history.FromStatus);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            history.ToStatus);

        Assert.Equal(
            Convert.FromBase64String(
                AssistanceRowVersion),
            context.Repository.OriginalRowVersion);

        Assert.Equal(2,context.Repository.OutboxMessages.Count);

        var outboxMessage =context.Repository.OutboxMessages.Single(message =>
                        message.EventType ==IntegrationEventNames.AiRecommendationReviewed);

        var allocationEvent =context.Repository.OutboxMessages.Single(message =>
                        message.EventType ==IntegrationEventNames.ResourceAllocationRequested);

        Assert.NotNull(allocationEvent);
        Assert.Equal(IntegrationEventNames.ResourceAllocationRequested,allocationEvent.EventType);

        Assert.Contains(
            "\"eventType\":\"ResourceAllocationRequested\"",
            allocationEvent.PayloadJson);

        Assert.Equal(
            IntegrationEventNames.AiRecommendationReviewed,
            outboxMessage.EventType);

        Assert.Equal(1, outboxMessage.EventVersion);

        Assert.Equal(
            IntegrationEventProducers.AssistanceService,
            outboxMessage.Producer);

        Assert.Equal(
            CorrelationId.ToString(),
            outboxMessage.CorrelationId);

        Assert.False(outboxMessage.IsPublished);
        Assert.Equal(0, outboxMessage.AttemptCount);

        Assert.Contains(
            "\"messageId\":",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"eventType\":\"AIRecommendationReviewed\"",
            outboxMessage.PayloadJson);

        Assert.Contains(
            $"\"correlationId\":\"{CorrelationId}\"",
            outboxMessage.PayloadJson,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            $"\"causationId\":\"{SourceMessageId}\"",
            outboxMessage.PayloadJson,
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            "\"producer\":\"AssistanceService\"",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"payload\":",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"humanDecision\":\"Approved\"",
            outboxMessage.PayloadJson);
    }

    [Fact]
    public async Task SubmitReviewAsync_Modified_TransitionsRequestAndStoresOverride()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();
        var coordinatorId = Guid.NewGuid();

        var reviewRequest =
            new SubmitAiReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId,
                IntelligenceRowVersion,
                AssistanceRowVersion,
                "Modified",
                "The AI recommendation understated " +
                "the operational priority.",
                "Priority and coordinator were reviewed.",
                ModifiedPriority: 2,
                ModifiedCoordinatorUserId:
                    coordinatorId,
                CorrelationId);

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            reviewRequest,
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(
            "Modified",
            result.Response.Decision);

        Assert.True(result.Response.IsFinalDecision);
        Assert.True(result.Response.WasOverridden);

        Assert.Equal(
            2,
            result.Response.ModifiedPriority);

        Assert.Equal(
            coordinatorId,
            result.Response.ModifiedCoordinatorUserId);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            context.Request.Status);

        Assert.Single(context.Repository.AiReviews);
        Assert.Single(context.Repository.History);

        Assert.Equal(2,context.Repository.OutboxMessages.Count);

        var outboxMessage =context.Repository.OutboxMessages.Single(message =>
                        message.EventType ==IntegrationEventNames.AiRecommendationReviewed);

        var allocationEvent =context.Repository.OutboxMessages.Single(message =>
                message.EventType == IntegrationEventNames.ResourceAllocationRequested);

        Assert.Contains(
            "\"eventType\":\"ResourceAllocationRequested\"",
            allocationEvent.PayloadJson);

        Assert.Contains(
            "\"humanDecision\":\"Modified\"",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"wasOverridden\":true",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"modifiedPriority\":2",
            outboxMessage.PayloadJson);

        Assert.Contains(context.Repository.OutboxMessages,message =>
            message.EventType == IntegrationEventNames.ResourceAllocationRequested);

    }

    [Fact]
    public async Task SubmitReviewAsync_Rejected_TransitionsRequestAndStoresOverride()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var reviewRequest =
            new SubmitAiReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId,
                IntelligenceRowVersion,
                AssistanceRowVersion,
                "Rejected",
                "The recommendation conflicts with " +
                "verified evidence.",
                "The evidence was reviewed manually.",
                ModifiedPriority: null,
                ModifiedCoordinatorUserId: null,
                CorrelationId);

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            reviewRequest,
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(
            "Rejected",
            result.Response.Decision);

        Assert.True(result.Response.WasOverridden);

        Assert.Equal(
            AssistanceRequestStatus.Rejected,
            context.Request.Status);

        var history =
            Assert.Single(context.Repository.History);

        Assert.Equal(
            AssistanceRequestStatus.Rejected,
            history.ToStatus);

        Assert.Equal(
            "The recommendation conflicts with " +
            "verified evidence.",
            history.Reason);

        Assert.DoesNotContain(context.Repository.OutboxMessages,message =>
                message.EventType == IntegrationEventNames.ResourceAllocationRequested);
    }

    [Fact]
    public async Task SubmitReviewAsync_Deferred_LeavesRequestAwaitingHumanDecision()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var reviewRequest =
            CreateDeferredReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId);

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            reviewRequest,
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(
            "Deferred",
            result.Response.Decision);

        Assert.False(result.Response.IsFinalDecision);
        Assert.False(result.Response.WasOverridden);

        Assert.Equal(
            AssistanceRequestStatus
                .AwaitingHumanDecision,
            context.Request.Status);

        var review =
            Assert.Single(context.Repository.AiReviews);

        Assert.Equal(
            AiReviewDecision.Deferred,
            review.Decision);

        Assert.Equal(1, review.ReviewSequence);

        Assert.Empty(context.Repository.History);

        var outboxMessage =
    Assert.Single(
        context.Repository.OutboxMessages);

        Assert.Equal(
            "AIRecommendationReviewed",
            outboxMessage.EventType);

        Assert.Contains(
            "\"humanDecision\":\"Deferred\"",
            outboxMessage.PayloadJson);

        Assert.Contains(
            "\"wasOverridden\":false",
            outboxMessage.PayloadJson);

        Assert.DoesNotContain(context.Repository.OutboxMessages,message =>
               message.EventType == IntegrationEventNames.ResourceAllocationRequested);
    }

    [Fact]
    public async Task SubmitReviewAsync_DeferredThenApproved_Succeeds()
    {
        var context =
            CreateAwaitingReviewContext();

        var firstReview =
            CreateReview(
                context.Request.Id,
                context.Recommendation,
                reviewSequence: 1,
                AiReviewDecision.Deferred,
                reviewNotes:
                    "Additional evidence is required.");

        context.Repository.AiReviews.Add(
            firstReview);

        var service =
            CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            CreateApprovedReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId),
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Response);

        Assert.Equal(2, result.Response.ReviewSequence);
        Assert.Equal("Approved", result.Response.Decision);

        Assert.Equal(
            AssistanceRequestStatus.Approved,
            context.Request.Status);

        Assert.Equal(
            2,
            context.Repository.AiReviews.Count);

        Assert.Single(context.Repository.History);
    }

    [Fact]
    public async Task SubmitReviewAsync_AfterFinalReview_ReturnsConflict()
    {
        var context = CreateAwaitingReviewContext();

        var finalReview = CreateReview(
            context.Request.Id,
            context.Recommendation,
            reviewSequence: 1,
            AiReviewDecision.Modified,
            overrideReason:
                "Priority was changed after human review.",
            modifiedPriority: 2);

        context.Repository.AiReviews.Add(finalReview);

        var transition = context.Request.TransitionTo(
            AssistanceRequestStatus.Approved,
            Guid.NewGuid(),
            "Priority was changed after human review.",
            DateTime.UtcNow);

        Assert.True(transition.IsSuccess);

        var service = CreateService(context.Repository);
        var reviewerId = Guid.NewGuid();

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            CreateApprovedReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId),
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AssistanceRequestAiReviewFailure.Conflict,
            result.Failure);

        Assert.Contains(
            "final",
            result.Error!,
            StringComparison.OrdinalIgnoreCase);

        Assert.Empty(context.Repository.OutboxMessages);
    }

    [Fact]
    public async Task SubmitReviewAsync_IntelligenceVersionMismatch_ReturnsConflict()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var reviewRequest =
            CreateApprovedReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId)
            with
            {
                IntelligenceRowVersion =
                    DifferentIntelligenceRowVersion
            };

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            reviewRequest,
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AssistanceRequestAiReviewFailure.Conflict,
            result.Failure);

        Assert.Contains(
            "version",
            result.Error!,
            StringComparison.OrdinalIgnoreCase);

        Assert.Empty(context.Repository.AiReviews);
        Assert.Empty(context.Repository.History);
    }

    [Fact]
    public async Task SubmitReviewAsync_StaleAssistanceVersion_ReturnsConcurrencyConflict()
    {
        var context =
            CreateAwaitingReviewContext();

        context.Repository.ThrowConcurrencyConflict =
            true;

        var service =
            CreateService(context.Repository);

        var reviewerId = Guid.NewGuid();

        var result = await service.SubmitReviewAsync(
            context.Request.Id,
            CreateApprovedReviewRequest(
                context.Recommendation
                    .IntelligenceRecommendationId),
            reviewerId,
            ReadAllAccess(reviewerId),
            CancellationToken.None);

        Assert.False(result.IsSuccess);

        Assert.Equal(
            AssistanceRequestAiReviewFailure
                .ConcurrencyConflict,
            result.Failure);

        Assert.Contains(
            "Reload",
            result.Error!,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ListReviewsAsync_ReturnsReviewsInChronologicalOrder()
    {
        var context =
            CreateAwaitingReviewContext();

        var earlier =
            CreateReview(
                context.Request.Id,
                context.Recommendation,
                reviewSequence: 1,
                AiReviewDecision.Deferred,
                reviewNotes:
                    "Additional evidence is required.",
                reviewedAtUtc:
                    DateTime.UtcNow.AddMinutes(-10));

        var later =
            CreateReview(
                context.Request.Id,
                context.Recommendation,
                reviewSequence: 2,
                AiReviewDecision.Approved,
                reviewedAtUtc:
                    DateTime.UtcNow);

        context.Repository.AiReviews.Add(later);
        context.Repository.AiReviews.Add(earlier);

        var service = CreateService(context.Repository);

        var result = await service.ListReviewsAsync(
            context.Request.Id,
            OwnerAccess(
                context.Request.RequesterUserId),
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

        Assert.Equal(
            1,
            items[0].ReviewSequence);

        Assert.Equal(
            2,
            items[1].ReviewSequence);
    }

    [Fact]
    public async Task ListReviewsAsync_OutOfScopeCaller_ReturnsNotFound()
    {
        var context =
            CreateAwaitingReviewContext();

        var service = CreateService(context.Repository);

        var result = await service.ListReviewsAsync(
            context.Request.Id,
            OwnerAccess(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsNotFound);
        Assert.Null(result.Items);
    }

    private static AiReviewTestContext
        CreateAwaitingReviewContext()
    {
        var repository =
            new FakeAssistanceRequestRepository();

        var assistanceRequest =
            CreateAwaitingHumanDecisionRequest();

        SetRequestRowVersion(
            assistanceRequest,
            AssistanceRowVersion);

        var recommendation =
            CreateRecommendation(
                assistanceRequest.Id,
                Guid.NewGuid());

        repository.Requests.Add(
            assistanceRequest);

        repository.AiRecommendations.Add(
            recommendation);

        return new AiReviewTestContext(
            repository,
            assistanceRequest,
            recommendation);
    }

    private static AssistanceRequest
        CreateAwaitingHumanDecisionRequest()
    {
        var request = new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-AI-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medical assistance is required.",
            4);

        ApplyTransition(
            request,
            AssistanceRequestStatus.UnderReview);

        ApplyTransition(
            request,
            AssistanceRequestStatus
                .AwaitingHumanDecision);

        return request;
    }

    private static AssistanceRequest CreateRequest()
    {
        return new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"AST-AI-{Guid.NewGuid():N}",
            "Medical",
            "Urgent medical assistance is required.",
            4);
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

    private static CaptureAiRecommendationRequest
    CreateCaptureRequest(
        Guid intelligenceRecommendationId)
    {
        return new CaptureAiRecommendationRequest(
            intelligenceRecommendationId,
            IntelligenceRowVersion,
            SourceMessageId,
            "AssistanceRequest",
            "MedicalPriority",
            "RuleBasedProvider",
            "1.0",
            0.91m,
            1,
            0.87m,
            "Medical priority is recommended.",
            DateTime.UtcNow.AddMinutes(-1),
            CorrelationId);
    }

    private static AssistanceRequestAiRecommendation
    CreateRecommendation(
        Guid requestId,
        Guid intelligenceRecommendationId)
    {
        return new AssistanceRequestAiRecommendation(
            requestId,
            intelligenceRecommendationId,
            Convert.FromBase64String(
                IntelligenceRowVersion),
            "AssistanceRequest",
            "MedicalPriority",
            "RuleBasedProvider",
            "1.0",
            0.91m,
            1,
            0.87m,
            "Medical priority is recommended.",
            DateTime.UtcNow.AddMinutes(-2),
            DateTime.UtcNow.AddMinutes(-1),
            SourceMessageId,
            CorrelationId);
    }

    private static SubmitAiReviewRequest
        CreateApprovedReviewRequest(
            Guid intelligenceRecommendationId)
    {
        return new SubmitAiReviewRequest(
            intelligenceRecommendationId,
            IntelligenceRowVersion,
            AssistanceRowVersion,
            "Approved",
            OverrideReason: null,
            ReviewNotes:
                "The recommendation was verified.",
            ModifiedPriority: null,
            ModifiedCoordinatorUserId: null,
            CorrelationId);
    }

    private static SubmitAiReviewRequest
        CreateDeferredReviewRequest(
            Guid intelligenceRecommendationId)
    {
        return new SubmitAiReviewRequest(
            intelligenceRecommendationId,
            IntelligenceRowVersion,
            AssistanceRowVersion,
            "Deferred",
            OverrideReason: null,
            ReviewNotes:
                "Additional evidence is required.",
            ModifiedPriority: null,
            ModifiedCoordinatorUserId: null,
            CorrelationId);
    }

    private static AssistanceRequestAiReview
        CreateReview(
            Guid requestId,
            AssistanceRequestAiRecommendation
                recommendation,
            int reviewSequence,
            AiReviewDecision decision,
            string? overrideReason = null,
            string? reviewNotes = null,
            int? modifiedPriority = null,
            Guid? modifiedCoordinatorUserId = null,
            DateTime? reviewedAtUtc = null)
    {
        return new AssistanceRequestAiReview(
            requestId,
            recommendation.Id,
            recommendation
                .IntelligenceRecommendationId,
            reviewSequence,
            decision,
            Guid.NewGuid(),
            reviewedAtUtc ?? DateTime.UtcNow,
            CorrelationId,
            overrideReason,
            reviewNotes,
            modifiedPriority,
            modifiedCoordinatorUserId);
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

    private static void SetRequestRowVersion(
        AssistanceRequest request,
        string base64Value)
    {
        var property = typeof(AssistanceRequest)
            .GetProperty(
                nameof(AssistanceRequest.RowVersion),
                BindingFlags.Instance
                | BindingFlags.Public
                | BindingFlags.NonPublic);

        Assert.NotNull(property);

        property.SetValue(
            request,
            Convert.FromBase64String(
                base64Value));
    }

    private sealed record AiReviewTestContext(
        FakeAssistanceRequestRepository Repository,
        AssistanceRequest Request,
        AssistanceRequestAiRecommendation
            Recommendation);

    private static AssistanceRequestAiReviewService
    CreateService(
        FakeAssistanceRequestRepository repository)
    {
        return new AssistanceRequestAiReviewService(
            repository,
            new SystemTextJsonIntegrationEventSerializer());
    }
}