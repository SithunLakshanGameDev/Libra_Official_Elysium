namespace Elysium.Operations.Application.Events;

public record VolunteerAssignmentCancelledEvent(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid AssignmentId,
    string AssignmentReference,
    Guid OpportunityId,
    Guid VolunteerId,
    Guid VolunteerUserId,
    string OpportunityTitle,
    DateTime StartUtc,
    string? CancelReason,
    Guid? CancelledByUserId);