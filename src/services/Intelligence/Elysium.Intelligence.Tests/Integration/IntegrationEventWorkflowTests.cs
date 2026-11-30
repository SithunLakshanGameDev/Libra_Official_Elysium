using System.Text.Json;
using Elysium.Intelligence.Application.Integration;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Contracts.IntegrationEvents;
using Elysium.Intelligence.Domain.Integration;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Elysium.Intelligence.Infrastructure.Persistence;
using Elysium.Intelligence.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Tests.Integration;

public sealed class IntegrationEventWorkflowTests
{
    [Fact]
    public async Task SubmittedRequest_StoresOneRecommendation_AndAnOutboxEvent()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var requestId = Guid.NewGuid();
        var messageId = Guid.NewGuid();
        var wrapped = Wrapper(
            IntegrationEventNames.AssistanceRequestSubmitted,
            Envelope(IntegrationEventNames.AssistanceRequestSubmitted, new
            {
                assistanceRequestId = requestId,
                referenceNumber = "AST-100",
                crisisId = Guid.NewGuid(),
                requestType = "Water",
                peopleAffected = 100,
                requesterUserId = Guid.NewGuid(),
                submittedAtUtc = DateTime.UtcNow
            }, messageId),
            messageId);

        await dispatcher.DispatchAsync(wrapped, CancellationToken.None);
        await dispatcher.DispatchAsync(wrapped, CancellationToken.None);

        var recommendation = await db.Recommendations.SingleAsync();
        Assert.Equal(requestId, recommendation.SubjectId);
        Assert.Equal(RecommendationKind.Priority, recommendation.Kind);
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
        Assert.Equal("rule-based", recommendation.ProviderName);
        Assert.Equal("2", recommendation.ProviderVersion);
        Assert.Equal(PriorityLevel.Low, recommendation.Priority);
        Assert.Equal(0.2000m, recommendation.Score);
        Assert.Equal(0.5500m, recommendation.Confidence);
        Assert.Contains("Omitted factors: urgency", recommendation.Explanation, StringComparison.Ordinal);

        var outbox = await db.OutboxMessages.SingleAsync();
        Assert.Equal(IntegrationEventNames.AiRecommendationGenerated, outbox.EventType);
        Assert.Equal(IntelligenceWorkflow.ProducerName, outbox.Producer);
        Assert.Null(outbox.PublishedAtUtc);
        using var document = JsonDocument.Parse(outbox.PayloadJson);
        Assert.Equal(IntegrationEventNames.AiRecommendationGenerated, document.RootElement.GetProperty("eventType").GetString());
        Assert.Equal(1, document.RootElement.GetProperty("eventVersion").GetInt32());
        Assert.Equal(messageId, document.RootElement.GetProperty("causationId").GetGuid());
        var payload = document.RootElement.GetProperty("payload");
        Assert.Equal(recommendation.Id, payload.GetProperty("recommendationId").GetGuid());
        Assert.Equal("rule-based", payload.GetProperty("providerName").GetString());
        Assert.Equal("AssistanceRequest", payload.GetProperty("subjectType").GetString());
        var rowVersion = payload.GetProperty("recommendationRowVersion").GetString();
        Assert.False(string.IsNullOrWhiteSpace(rowVersion));
        Assert.NotEmpty(Convert.FromBase64String(rowVersion!));
        Assert.Equal(1, await db.InboxMessages.CountAsync());
    }

    [Fact]
    public async Task SubmittedRequest_WithAnUnsupportedVersion_DoesNotPublish()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var json = Envelope(IntegrationEventNames.AssistanceRequestSubmitted, new
        {
            assistanceRequestId = Guid.NewGuid(),
            peopleAffected = 10,
            requesterUserId = Guid.NewGuid(),
            submittedAtUtc = DateTime.UtcNow
        }, Guid.NewGuid(), version: 2);

        var action = () => dispatcher.DispatchAsync(json, CancellationToken.None);

        await Assert.ThrowsAsync<PermanentIntegrationException>(action);
        Assert.Equal(0, await db.Recommendations.CountAsync());
        Assert.Equal(0, await db.OutboxMessages.CountAsync());
    }

    [Fact]
    public async Task ReviewedRecommendation_RecordsEachHumanDecisionOnce()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var requestId = Guid.NewGuid();
        await dispatcher.DispatchAsync(Envelope(IntegrationEventNames.AssistanceRequestSubmitted, new
        {
            assistanceRequestId = requestId,
            peopleAffected = 100,
            requesterUserId = Guid.NewGuid(),
            submittedAtUtc = DateTime.UtcNow
        }, Guid.NewGuid()), CancellationToken.None);
        var recommendation = await db.Recommendations.SingleAsync();
        var priority = recommendation.Priority;
        var score = recommendation.Score;

        await dispatcher.DispatchAsync(Review(recommendation.Id, "Deferred", null), CancellationToken.None);
        recommendation = await db.Recommendations.SingleAsync();
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
        Assert.Equal(0, await db.HumanReviews.CountAsync());
        Assert.Contains(
            "recommendation.deferred",
            await db.AuditRecords.Select(x => x.Action).ToListAsync());

        await dispatcher.DispatchAsync(Review(recommendation.Id, "Modified", "Coordinator raised the priority.", 4), CancellationToken.None);
        recommendation = await db.Recommendations.SingleAsync();
        Assert.Equal(RecommendationStatus.Accepted, recommendation.Status);
        Assert.Equal(priority, recommendation.Priority);
        Assert.Equal(score, recommendation.Score);
        var review = await db.HumanReviews.SingleAsync();
        Assert.Equal(ReviewDecision.Modified, review.Decision);
        Assert.Equal("Coordinator raised the priority.", review.OverrideReason);

        await dispatcher.DispatchAsync(Review(recommendation.Id, "Approved", null), CancellationToken.None);
        Assert.Equal(1, await db.HumanReviews.CountAsync());
    }

    [Fact]
    public async Task ReviewedRecommendation_WithoutAnOverrideReason_StaysWaiting()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var requestId = Guid.NewGuid();
        await dispatcher.DispatchAsync(Envelope(IntegrationEventNames.AssistanceRequestSubmitted, new
        {
            assistanceRequestId = requestId,
            peopleAffected = 20,
            requesterUserId = Guid.NewGuid(),
            submittedAtUtc = DateTime.UtcNow
        }, Guid.NewGuid()), CancellationToken.None);
        var recommendation = await db.Recommendations.SingleAsync();

        var action = () => dispatcher.DispatchAsync(Review(recommendation.Id, "Rejected", null), CancellationToken.None);

        await Assert.ThrowsAsync<PermanentIntegrationException>(action);
        Assert.Equal(RecommendationStatus.AwaitingReview, (await db.Recommendations.SingleAsync()).Status);
        Assert.Equal(0, await db.HumanReviews.CountAsync());
    }

    [Fact]
    public async Task ReviewedRecommendation_WhenTheRecommendationIsMissing_CanBeRetried()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);

        var action = () => dispatcher.DispatchAsync(Review(Guid.NewGuid(), "Approved", null), CancellationToken.None);

        await Assert.ThrowsAsync<RecommendationNotReadyException>(action);
        Assert.Equal(0, await db.InboxMessages.CountAsync());
    }

    [Fact]
    public async Task WorkflowEvents_SendOneSandboxEmail_AndIgnoreRedelivery()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var requestId = Guid.NewGuid();
        var allocated = Envelope(IntegrationEventNames.ResourceAllocated, new
        {
            assistanceRequestId = requestId,
            resourceItemId = Guid.NewGuid(),
            reservationId = Guid.NewGuid(),
            allocationId = Guid.NewGuid(),
            quantity = 4,
            succeeded = true
        }, Guid.NewGuid());

        await dispatcher.DispatchAsync(allocated, CancellationToken.None);
        await dispatcher.DispatchAsync(allocated, CancellationToken.None);
        await dispatcher.DispatchAsync(Envelope(IntegrationEventNames.ShelterAssigned, new
        {
            assistanceRequestId = requestId,
            shelterId = Guid.NewGuid(),
            assignmentId = Guid.NewGuid()
        }, Guid.NewGuid()), CancellationToken.None);

        var volunteerId = Guid.NewGuid();
        var volunteer = IntegrationEventSerializer.Serialize(new
        {
            eventId = volunteerId,
            occurredAtUtc = DateTime.UtcNow,
            assignmentId = Guid.NewGuid(),
            taskId = Guid.NewGuid(),
            volunteerId = Guid.NewGuid(),
            volunteerUserId = Guid.NewGuid(),
            assignedByUserId = Guid.NewGuid(),
            taskTitle = "Carry water",
            startUtc = DateTime.UtcNow,
            endUtc = DateTime.UtcNow.AddHours(2)
        });
        await dispatcher.DispatchAsync(volunteer, CancellationToken.None);
        await dispatcher.DispatchAsync(volunteer, CancellationToken.None);

        var attempts = await db.NotificationAttempts.OrderBy(x => x.CreatedAtUtc).ToListAsync();
        Assert.Equal(3, attempts.Count);
        Assert.All(attempts, attempt =>
        {
            Assert.Equal(WorkflowNotificationOptions.DefaultRecipient, attempt.Recipient);
            Assert.Equal(EmailTemplates.WorkflowNotice, attempt.TemplateKey);
            Assert.Equal(1, attempt.AttemptCount);
            Assert.True(attempt.IsTerminal);
        });
        Assert.Equal(2, attempts.Count(x => x.SubjectType == "AssistanceRequest"));
        Assert.Equal(1, attempts.Count(x => x.SubjectType == "VolunteerAssignment"));
    }

    [Fact]
    public async Task NotificationRequested_ForSms_DoesNotSendEmail()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        var json = Envelope(IntegrationEventNames.NotificationRequested, new
        {
            subjectId = Guid.NewGuid(),
            subjectType = "AssistanceRequest",
            channel = "Sms",
            decision = "allocation"
        }, Guid.NewGuid());

        await dispatcher.DispatchAsync(json, CancellationToken.None);
        await dispatcher.DispatchAsync(json, CancellationToken.None);

        Assert.Equal(0, await db.NotificationAttempts.CountAsync());
        Assert.Equal(1, await db.AuditRecords.CountAsync(x => x.Action == "notification.sms.not-sent"));
    }

    [Fact]
    public async Task OutboxPublisher_PublishesOnce_AndDeadLettersAfterRepeatedFailure()
    {
        await using var db = CreateDb();
        var dispatcher = CreateDispatcher(db);
        await dispatcher.DispatchAsync(Envelope(IntegrationEventNames.AssistanceRequestSubmitted, new
        {
            assistanceRequestId = Guid.NewGuid(),
            peopleAffected = 100,
            requesterUserId = Guid.NewGuid(),
            submittedAtUtc = DateTime.UtcNow
        }, Guid.NewGuid()), CancellationToken.None);

        var store = new IntegrationEventStore(db);
        var recording = new RecordingPublisher();
        var publisher = new OutboxDispatchService(store, recording);
        await publisher.PublishPendingAsync(CancellationToken.None);
        await publisher.PublishPendingAsync(CancellationToken.None);

        Assert.Single(recording.Published);
        Assert.NotNull((await db.OutboxMessages.SingleAsync()).PublishedAtUtc);

        var failing = new OutboxMessage(
            Guid.NewGuid(),
            IntegrationEventNames.AiRecommendationGenerated,
            1,
            """{"eventType":"AIRecommendationGenerated"}""",
            Guid.NewGuid().ToString("D"),
            IntelligenceWorkflow.ProducerName,
            DateTime.UtcNow);
        db.OutboxMessages.Add(failing);
        await db.SaveChangesAsync();
        var broken = new OutboxDispatchService(store, new ThrowingPublisher());
        for (var attempt = 0; attempt < OutboxMessage.MaxAttempts + 1; attempt++)
        {
            await broken.PublishPendingAsync(CancellationToken.None);
        }

        var dead = await db.OutboxMessages.SingleAsync(x => x.Id == failing.Id);
        Assert.Equal(OutboxMessage.MaxAttempts, dead.AttemptCount);
        Assert.NotNull(dead.DeadLetteredAtUtc);
        Assert.Null(dead.PublishedAtUtc);
    }

    private static IntelligenceDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<IntelligenceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new IntelligenceDbContext(options);
    }

    private static IntegrationEventDispatcher CreateDispatcher(IntelligenceDbContext db)
    {
        return new IntegrationEventDispatcher(
            new IntegrationEventStore(db),
            new FallbackAiRecommendationProvider(
                new ExternalAiProviderAdapter(),
                new RuleBasedRecommendationProvider()),
            new EmailDeliveryService(
                new SandboxEmailSender(),
                new EmailDeliveryStore(db),
                new EmailDeliveryOptions()),
            new WorkflowNotificationOptions(null),
            new UserNotificationService(db));
    }

    private static string Envelope(string eventType, object payload, Guid messageId, int version = 1)
    {
        return IntegrationEventSerializer.Serialize(new
        {
            messageId,
            eventType,
            eventVersion = version,
            occurredAtUtc = DateTime.UtcNow,
            correlationId = Guid.NewGuid(),
            causationId = messageId,
            producer = "AssistanceService",
            payload
        });
    }

    private static string Wrapper(string eventType, string payloadJson, Guid eventId)
    {
        return IntegrationEventSerializer.Serialize(new
        {
            eventId,
            eventType,
            eventVersion = 1,
            payloadJson,
            correlationId = Guid.NewGuid().ToString("D"),
            producer = "AssistanceService",
            occurredAtUtc = DateTime.UtcNow
        });
    }

    private static string Review(Guid recommendationId, string decision, string? reason, int? modifiedPriority = null)
    {
        return Envelope(IntegrationEventNames.AiRecommendationReviewed, new
        {
            assistanceRequestId = Guid.NewGuid(),
            intelligenceRecommendationId = recommendationId,
            aiReviewId = Guid.NewGuid(),
            reviewSequence = 1,
            originalRecommendationKind = "Priority",
            humanDecision = decision,
            wasOverridden = reason is not null,
            modifiedPriority,
            overrideReason = reason,
            reviewedByUserId = Guid.NewGuid(),
            reviewedAtUtc = DateTime.UtcNow
        }, Guid.NewGuid());
    }

    private sealed class RecordingPublisher : IIntegrationEventPublisher
    {
        public List<Guid> Published { get; } = [];

        public Task PublishAsync(
            Guid messageId,
            string eventType,
            int eventVersion,
            string payloadJson,
            string correlationId,
            string producer,
            DateTime occurredAtUtc,
            CancellationToken cancellationToken)
        {
            Published.Add(messageId);
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingPublisher : IIntegrationEventPublisher
    {
        public Task PublishAsync(
            Guid messageId,
            string eventType,
            int eventVersion,
            string payloadJson,
            string correlationId,
            string producer,
            DateTime occurredAtUtc,
            CancellationToken cancellationToken)
        {
            throw new InvalidOperationException("The broker is down.");
        }
    }
}
