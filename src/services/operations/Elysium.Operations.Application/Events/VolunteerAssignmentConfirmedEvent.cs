namespace Elysium.Operations.Application.Events;

public record VolunteerAssignmentConfirmedEvent(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid AssignmentId,
    string AssignmentReference,
    Guid OpportunityId,
    Guid VolunteerId,
    Guid VolunteerUserId,
    string? VolunteerEmail,
    string OpportunityTitle,
    DateTime StartUtc,
    DateTime EndUtc,
    Guid ConfirmedByUserId,
    Guid? ShelterId);