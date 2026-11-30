using static Elysium.Assistance.Domain.UtcGuard;

namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed class AssistanceRequest
{
    private AssistanceRequest()
    {
    }

    public static readonly Guid GuestSubmissionActorId =
        new("00000000-0000-0000-0000-000000000001");

    public AssistanceRequest(
        Guid crisisId,
        Guid requesterUserId,
        string referenceNumber,
        string requestType,
        string description,
        int peopleAffected,
        Guid? operationalAreaId = null,
        string urgency = "Medium")
    {
        if (crisisId == Guid.Empty)
        {
            throw new ArgumentException(
                "Crisis ID is required.",
                nameof(crisisId));
        }

        if (requesterUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Requester user ID is required.",
                nameof(requesterUserId));
        }

        if (string.IsNullOrWhiteSpace(referenceNumber))
        {
            throw new ArgumentException(
                "Reference number is required.",
                nameof(referenceNumber));
        }

        if (string.IsNullOrWhiteSpace(requestType))
        {
            throw new ArgumentException(
                "Request type is required.",
                nameof(requestType));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Description is required.",
                nameof(description));
        }

        if (peopleAffected <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(peopleAffected),
                "People affected must be greater than zero.");
        }

        Id = Guid.NewGuid();
        CrisisId = crisisId;
        OperationalAreaId = operationalAreaId;
        if (string.IsNullOrWhiteSpace(urgency))
        {
            throw new ArgumentException(
                "Urgency is required.",
                nameof(urgency));
        }

        RequesterUserId = requesterUserId;
        ReferenceNumber = referenceNumber.Trim();
        RequestType = requestType.Trim();
        Description = description.Trim();
        PeopleAffected = peopleAffected;
        Urgency = urgency.Trim();
        Status = AssistanceRequestStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = SubmittedAtUtc;
    }

    public static AssistanceRequest SubmitAsGuest(
        Guid crisisId,
        string referenceNumber,
        string requestType,
        string description,
        int peopleAffected,
        string guestContactName,
        string guestContactPhone,
        string? guestContactEmail,
        string trackingCodeHash,
        string urgency,
        Guid? operationalAreaId = null)
    {
        if (crisisId == Guid.Empty)
        {
            throw new ArgumentException(
                "Crisis ID is required.",
                nameof(crisisId));
        }

        if (string.IsNullOrWhiteSpace(referenceNumber))
        {
            throw new ArgumentException(
                "Reference number is required.",
                nameof(referenceNumber));
        }

        if (string.IsNullOrWhiteSpace(requestType))
        {
            throw new ArgumentException(
                "Request type is required.",
                nameof(requestType));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Description is required.",
                nameof(description));
        }

        if (peopleAffected <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(peopleAffected),
                "People affected must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(guestContactName))
        {
            throw new ArgumentException(
                "Guest contact name is required.",
                nameof(guestContactName));
        }

        if (string.IsNullOrWhiteSpace(guestContactPhone))
        {
            throw new ArgumentException(
                "Guest contact phone is required.",
                nameof(guestContactPhone));
        }

        if (string.IsNullOrWhiteSpace(trackingCodeHash))
        {
            throw new ArgumentException(
                "Tracking code hash is required.",
                nameof(trackingCodeHash));
        }

        if (string.IsNullOrWhiteSpace(urgency))
        {
            throw new ArgumentException(
                "Urgency is required.",
                nameof(urgency));
        }

        var normalizedUrgency = urgency.Trim();
        if (!string.Equals(normalizedUrgency, "High", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(normalizedUrgency, "Critical", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Guest emergency requests require High or Critical urgency.",
                nameof(urgency));
        }

        var request = new AssistanceRequest
        {
            Id = Guid.NewGuid(),
            CrisisId = crisisId,
            OperationalAreaId = operationalAreaId,
            RequesterUserId = null,
            ReferenceNumber = referenceNumber.Trim(),
            RequestType = requestType.Trim(),
            Description = description.Trim(),
            PeopleAffected = peopleAffected,
            GuestContactName = guestContactName.Trim(),
            GuestContactPhone = guestContactPhone.Trim(),
            GuestContactEmail = string.IsNullOrWhiteSpace(guestContactEmail)
                ? null
                : guestContactEmail.Trim(),
            TrackingCodeHash = trackingCodeHash.Trim(),
            Urgency = normalizedUrgency,
            Status = AssistanceRequestStatus.Submitted,
            SubmittedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        return request;
    }

    public AssistanceRequestChangeResult TransitionTo(
    AssistanceRequestStatus targetStatus,
    Guid actorUserId,
    string? reason,
    DateTime occurredAtUtc)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }

        EnsureUtc(occurredAtUtc);

        if (Status == AssistanceRequestStatus.Approved
            && targetStatus == AssistanceRequestStatus.Assigned)
        {
            return AssistanceRequestChangeResult.Failed(
                "Use the assignment operation to assign " +
                "an approved assistance request.");
        }

        if (Status == AssistanceRequestStatus.Assigned
            && targetStatus == AssistanceRequestStatus.Approved)
        {
            return AssistanceRequestChangeResult.Failed(
                "Use the unassignment operation to return " +
                "an assigned request to approved status.");
        }

        if (targetStatus == AssistanceRequestStatus.Closed)
        {
            return AssistanceRequestChangeResult.Failed(
                "Use the closure operation to close " +
                "a fulfilled assistance request.");
        }

        var evaluation = AssistanceRequestLifecycle.Evaluate(
            Status,
            targetStatus);

        if (!evaluation.IsAllowed)
        {
            return AssistanceRequestChangeResult.Failed(
                evaluation.Error
                ?? "The requested transition is not allowed.");
        }

        if (evaluation.ReasonRequired
            && string.IsNullOrWhiteSpace(reason))
        {
            return AssistanceRequestChangeResult.Failed(
                $"A reason is required when transitioning " +
                $"from {Status} to {targetStatus}.");
        }

        var previousStatus = Status;

        Status = targetStatus;
        UpdatedAtUtc = occurredAtUtc;

        var history = new AssistanceRequestStatusHistory(
            Id,
            previousStatus,
            targetStatus,
            actorUserId,
            NormalizeOptionalReason(reason));

        return AssistanceRequestChangeResult.Succeeded(
            history);
    }

    public AssistanceRequestChangeResult AssignCoordinator(
    Guid coordinatorUserId,
    Guid actorUserId,
    string? reason,
    DateTime occurredAtUtc)
    {
        if (coordinatorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Coordinator user ID is required.",
                nameof(coordinatorUserId));
        }

        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }

        EnsureUtc(occurredAtUtc);

        var evaluation = AssistanceRequestLifecycle.Evaluate(
            Status,
            AssistanceRequestStatus.Assigned);

        if (!evaluation.IsAllowed)
        {
            return AssistanceRequestChangeResult.Failed(
                evaluation.Error
                ?? "The request cannot be assigned.");
        }

        var previousStatus = Status;

        AssignedCoordinatorUserId = coordinatorUserId;
        Status = AssistanceRequestStatus.Assigned;
        UpdatedAtUtc = occurredAtUtc;

        var history = new AssistanceRequestStatusHistory(
            Id,
            previousStatus,
            AssistanceRequestStatus.Assigned,
            actorUserId,
            NormalizeOptionalReason(reason));

        return AssistanceRequestChangeResult.Succeeded(
            history);
    }

    public AssistanceRequestChangeResult UnassignCoordinator(
    Guid actorUserId,
    string reason,
    DateTime occurredAtUtc)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "An unassignment reason is required.",
                nameof(reason));
        }

        EnsureUtc(occurredAtUtc);

        var evaluation = AssistanceRequestLifecycle.Evaluate(
            Status,
            AssistanceRequestStatus.Approved);

        if (!evaluation.IsAllowed)
        {
            return AssistanceRequestChangeResult.Failed(
                evaluation.Error
                ?? "The request cannot be unassigned.");
        }

        var previousStatus = Status;

        AssignedCoordinatorUserId = null;
        Status = AssistanceRequestStatus.Approved;
        UpdatedAtUtc = occurredAtUtc;

        var history = new AssistanceRequestStatusHistory(
            Id,
            previousStatus,
            AssistanceRequestStatus.Approved,
            actorUserId,
            reason.Trim());

        return AssistanceRequestChangeResult.Succeeded(
            history);
    }

    public AssistanceRequestChangeResult Close(
    Guid actorUserId,
    string closureReason,
    DateTime occurredAtUtc)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }

        if (string.IsNullOrWhiteSpace(closureReason))
        {
            throw new ArgumentException(
                "A closure reason is required.",
                nameof(closureReason));
        }

        EnsureUtc(occurredAtUtc);

        var evaluation = AssistanceRequestLifecycle.Evaluate(
            Status,
            AssistanceRequestStatus.Closed);

        if (!evaluation.IsAllowed)
        {
            return AssistanceRequestChangeResult.Failed(
                evaluation.Error
                ?? "The request cannot be closed.");
        }

        var previousStatus = Status;
        var normalizedReason = closureReason.Trim();

        Status = AssistanceRequestStatus.Closed;
        ClosedByUserId = actorUserId;
        ClosedAtUtc = occurredAtUtc;
        ClosureReason = normalizedReason;
        UpdatedAtUtc = occurredAtUtc;

        var history = new AssistanceRequestStatusHistory(
            Id,
            previousStatus,
            AssistanceRequestStatus.Closed,
            actorUserId,
            normalizedReason);

        return AssistanceRequestChangeResult.Succeeded(
            history);
    }

    private static string? NormalizeOptionalReason(
        string? reason)
    {
        return string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();
    }

    public Guid Id { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;

    public Guid CrisisId { get; private set; }

    public Guid? OperationalAreaId { get; private set; }

    public Guid? RequesterUserId { get; private set; }

    public string? GuestContactName { get; private set; }

    public string? GuestContactPhone { get; private set; }

    public string? GuestContactEmail { get; private set; }

    public string? TrackingCodeHash { get; private set; }

    public string Urgency { get; private set; } = "Medium";

    public string RequestType { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int PeopleAffected { get; private set; }

    public AssistanceRequestStatus Status { get; private set; }

    public Guid? AssignedCoordinatorUserId { get; private set; }

    public Guid? ClosedByUserId { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }

    public string? ClosureReason { get; private set; }

    public DateTime SubmittedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}