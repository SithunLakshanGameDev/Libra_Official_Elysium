namespace Elysium.Operations.Application.Events;

/// <summary>
/// Integration event published after a volunteer is assigned to a task.
/// IMPORTANT: align the fields/namespace with the team's approved event contract
/// (ideally move this record into src/building-blocks so consumers share it). No personal data (phone) is included.
/// </summary>
public record VolunteerAssignedEvent(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid AssignmentId,
    Guid TaskId,
    Guid VolunteerId,
    Guid VolunteerUserId,
    Guid? ShelterId,
    Guid AssignedByUserId,
    string TaskTitle,
    DateTime StartUtc,
    DateTime EndUtc);
