namespace Elysium.Intelligence.Application.Integration;

public sealed class AssistanceRequestSubmittedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public string? ReferenceNumber { get; init; }

    public Guid CrisisId { get; init; }

    public Guid? OperationalAreaId { get; init; }

    public string? RequestType { get; init; }

    public int PeopleAffected { get; init; }

    public Guid RequesterUserId { get; init; }

    public DateTime SubmittedAtUtc { get; init; }
}

public sealed class AiRecommendationReviewedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public Guid IntelligenceRecommendationId { get; init; }

    public Guid AiReviewId { get; init; }

    public int ReviewSequence { get; init; }

    public string? OriginalRecommendationKind { get; init; }

    public int? OriginalRecommendedPriority { get; init; }

    public string? HumanDecision { get; init; }

    public bool WasOverridden { get; init; }

    public int? ModifiedPriority { get; init; }

    public Guid? ModifiedCoordinatorUserId { get; init; }

    public string? OverrideReason { get; init; }

    public Guid ReviewedByUserId { get; init; }

    public DateTime ReviewedAtUtc { get; init; }
}

public sealed class ResourceAllocatedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public bool Succeeded { get; init; }
}

public sealed class ShelterAssignedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public Guid ShelterId { get; init; }

    public Guid AssignmentId { get; init; }
}

public sealed class NotificationRequestedPayload
{
    public Guid SubjectId { get; init; }

    public string? SubjectType { get; init; }

    public string? Channel { get; init; }

    public string? Recipient { get; init; }

    public string? Priority { get; init; }

    public string? Decision { get; init; }
}

public sealed class VolunteerAssignedPayload
{
    public Guid EventId { get; init; }

    public Guid AssignmentId { get; init; }

    public Guid TaskId { get; init; }

    public Guid VolunteerId { get; init; }
}
