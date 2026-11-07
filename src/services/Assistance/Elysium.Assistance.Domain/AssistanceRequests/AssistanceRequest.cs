namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed class AssistanceRequest
{
    private AssistanceRequest()
    {
    }

    public AssistanceRequest(
        Guid crisisId,
        Guid requesterUserId,
        string referenceNumber,
        string requestType,
        string description,
        int peopleAffected,
        Guid? operationalAreaId = null)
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
        RequesterUserId = requesterUserId;
        ReferenceNumber = referenceNumber.Trim();
        RequestType = requestType.Trim();
        Description = description.Trim();
        PeopleAffected = peopleAffected;
        Status = AssistanceRequestStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = SubmittedAtUtc;
    }

    public Guid Id { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;

    public Guid CrisisId { get; private set; }

    public Guid? OperationalAreaId { get; private set; }

    public Guid RequesterUserId { get; private set; }

    public string RequestType { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int PeopleAffected { get; private set; }

    public AssistanceRequestStatus Status { get; private set; }

    public Guid? AssignedCoordinatorUserId { get; private set; }

    public DateTime SubmittedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}