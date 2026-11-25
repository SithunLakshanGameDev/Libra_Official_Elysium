using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.IntegrationEvents;
using MassTransit;

namespace Elysium.Assistance.Infrastructure.Messaging.Consumers;

public sealed class AIRecommendationGeneratedConsumer
    : IConsumer<
        IntegrationEventEnvelope<
            AIRecommendationGenerated>>
{
    private const string ConsumerName =
        "Assistance.AIRecommendationGenerated.v1";

    private readonly IAssistanceRequestAiReviewService _reviewService;

    private readonly IAssistanceRequestRepository _repository;

    public AIRecommendationGeneratedConsumer(IAssistanceRequestAiReviewService reviewService,IAssistanceRequestRepository repository)
    {
        _reviewService = reviewService;
        _repository = repository;
    }

    public async Task Consume(ConsumeContext<IntegrationEventEnvelope<AIRecommendationGenerated>> context)
    {
        var message = context.Message;

        var existingInbox = await _repository.GetInboxMessageAsync(message.MessageId,ConsumerName,context.CancellationToken);

        if (existingInbox is not null)
        { return; }

        var payload = message.Payload;

        var captureRequest = new CaptureAiRecommendationRequest(
                IntelligenceRecommendationId:
                    payload.RecommendationId,
                IntelligenceRowVersion:
                    payload.RecommendationRowVersion,
                SourceMessageId:
                    message.MessageId,
                SubjectType:
                    payload.SubjectType,
                RecommendationKind:
                    payload.RecommendationKind,
                ProviderName:
                    payload.ProviderName,
                ProviderVersion:
                    payload.ProviderVersion,
                Confidence:
                    payload.Confidence,
                RecommendedPriority:
                    payload.RecommendedPriority,
                Score:
                    payload.Score,
                Explanation:
                    payload.Explanation,
                GeneratedAtUtc:
                    payload.GeneratedAtUtc,
                CorrelationId:
                    message.CorrelationId);

        var inboxMessage = new InboxMessage(
        messageId:
            message.MessageId,
        eventType:
            message.EventType,
        eventVersion:
            message.EventVersion,
        correlationId:
            message.CorrelationId,
        causationId:
            message.CausationId,
        consumerName:
            ConsumerName,
        receivedAtUtc:
            DateTime.UtcNow);

        if (!string.Equals(
        payload.SubjectType,
        "AssistanceRequest",
        StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var accessContext = new AssistanceRequestAccessContext(
            UserId: Guid.Empty,
            CanReadAll: true,
            PermittedCrisisIds:
                new HashSet<Guid>(),
            PermittedOperationalAreaIds:
                new HashSet<Guid>());

        var captureResult =
            await _reviewService.CaptureAsync(
                payload.SubjectId,
                captureRequest,
                accessContext,
                context.CancellationToken);

        if (!captureResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Failed to capture AI recommendation. " +
                $"Reason: {captureResult.Failure}");
        }

        _repository.AddInboxMessage(
            inboxMessage);

        inboxMessage.MarkProcessed(
            DateTime.UtcNow);

        await _repository.SaveChangesAsync(
            context.CancellationToken);
    }
}