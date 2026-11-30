using MassTransit;

namespace Elysium.Intelligence.Infrastructure.Messaging;

[MessageUrn("Elysium.Assistance.Infrastructure.Messaging:PublishedOutboxMessage")]
public sealed record PublishedOutboxMessage(
    Guid EventId,
    string EventType,
    int EventVersion,
    string PayloadJson,
    string CorrelationId,
    string Producer,
    DateTime OccurredAtUtc);

[MessageUrn("Elysium.Operations.Application.Events:VolunteerAssignedEvent")]
public sealed record VolunteerAssignedEvent(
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
