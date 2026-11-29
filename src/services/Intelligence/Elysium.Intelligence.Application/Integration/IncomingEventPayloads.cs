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

public sealed class VolunteerParticipationRequestedPayload
{
    public Guid ParticipationRequestId { get; init; }

    public Guid CoordinatorUserId { get; init; }

    public Guid VolunteerUserId { get; init; }

    public string? OpportunityName { get; init; }

    public string? ReferenceNumber { get; init; }
}

public sealed class VolunteerAssignmentConfirmedPayload
{
    public Guid AssignmentId { get; init; }

    public Guid VolunteerUserId { get; init; }

    public string? VolunteerEmail { get; init; }

    public string? OpportunityName { get; init; }

    public string? ReferenceNumber { get; init; }

    public string? Location { get; init; }

    public string? ScheduledAtUtc { get; init; }

    public string? ReportingInstructions { get; init; }

    public string? CancelInstructions { get; init; }
}

public sealed class VolunteerAssignmentCancelledPayload
{
    public Guid AssignmentId { get; init; }

    public Guid CoordinatorUserId { get; init; }

    public Guid VolunteerUserId { get; init; }

    public string? OpportunityName { get; init; }

    public string? Reason { get; init; }
}

public sealed class VolunteerApplicationDecisionPayload
{
    public Guid ApplicationId { get; init; }

    public Guid VolunteerUserId { get; init; }

    public string? Decision { get; init; }

    public string? OpportunityName { get; init; }
}

public sealed class AlertPublishedPayload
{
    public Guid AlertId { get; init; }

    public string? Severity { get; init; }

    public string? Title { get; init; }

    public string? Body { get; init; }

    public string? TargetRole { get; init; }

    public string? Link { get; init; }
}
