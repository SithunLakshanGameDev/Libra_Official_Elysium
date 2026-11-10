namespace Elysium.Assistance.Domain.AssistanceRequests;

public enum AssistanceRequestStatus
{
    Submitted = 1,
    UnderReview = 2,
    AwaitingHumanDecision = 3,
    Approved = 4,
    Rejected = 5,
    Assigned = 6,
    InProgress = 7,
    Fulfilled = 8,
    Closed = 9,
    Cancelled = 10
}