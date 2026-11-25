namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record ResourceAllocationRequested(
    Guid AssistanceRequestId,
    Guid AiReviewId,
    Guid IntelligenceRecommendationId,
    string RequestType,
    int PeopleAffected,
    int? Priority,
    Guid? PreferredCoordinatorUserId,
    Guid RequestedByUserId,
    DateTime RequestedAtUtc);