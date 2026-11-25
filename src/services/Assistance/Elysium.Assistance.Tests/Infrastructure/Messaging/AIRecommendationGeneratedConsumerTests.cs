using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.IntegrationEvents;
using Elysium.Assistance.Infrastructure.Messaging.Consumers;
using Moq;
using System.Timers;

namespace Elysium.Assistance.Tests.Infrastructure.Messaging;

public sealed class AIRecommendationGeneratedConsumerTests
{
    [Fact]
    public async Task
        Consume_WhenInboxMessageExists_ReturnsWithoutProcessing()
    {
        // Arrange
        var repository =
            new Mock<IAssistanceRequestRepository>();

        var reviewService =
            new Mock<IAssistanceRequestAiReviewService>();

        var messageId =
            Guid.NewGuid();

        repository
            .Setup(item =>
                item.GetInboxMessageAsync(
                    messageId,
                    "Assistance.AIRecommendationGenerated.v1",
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new InboxMessage(
                    messageId,
                    "AIRecommendationGenerated",
                    1,
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    "Assistance.AIRecommendationGenerated.v1",
                    DateTime.UtcNow));

        var consumer = new AIRecommendationGeneratedConsumer(
                reviewService.Object,
                repository.Object);

        var envelope =
            new IntegrationEventEnvelope<
                AIRecommendationGenerated>(
                MessageId: messageId,
                EventType:
                    "AIRecommendationGenerated",
                EventVersion: 1,
                OccurredAtUtc:
                    DateTime.UtcNow,
                CorrelationId:
                    Guid.NewGuid(),
                CausationId:
                    Guid.NewGuid(),
                Producer:
                    "IntelligenceService",
                Payload:
                    new AIRecommendationGenerated(
                        Guid.NewGuid(),
                        "AAAAAAAAAAE=",
                        "AssistanceRequest",
                        Guid.NewGuid(),
                        "MedicalPriority",
                        "RuleBasedProvider",
                        "1.0",
                        0.91m,
                        1,
                        0.87m,
                        "Recommended priority.",
                        DateTime.UtcNow));

        var context =
            Mock.Of<MassTransit.ConsumeContext<
                IntegrationEventEnvelope<
                    AIRecommendationGenerated>>>(
                item =>
                    item.Message == envelope
                    && item.CancellationToken
                        == CancellationToken.None);

        // Act
        await consumer.Consume(
            context);

        // Assert

        reviewService.Verify(
            item =>
                item.CaptureAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<
                        Contracts.AssistanceRequests
                            .AiReviews
                            .CaptureAiRecommendationRequest>(),
                    It.IsAny<AssistanceRequestAccessContext>(),
                    It.IsAny<CancellationToken>()),
            Times.Never);

        repository.Verify(
            item =>
                item.AddInboxMessage(
                    It.IsAny<InboxMessage>()),
            Times.Never);
    }
}