namespace Elysium.Assistance.Domain.AssistanceRequests.Escalations;

public static class AssistanceRequestEscalationPolicy
{
    public static bool CanEscalate(
        AssistanceRequestStatus status)
    {
        return status is
            AssistanceRequestStatus.UnderReview
            or AssistanceRequestStatus
                .AwaitingHumanDecision
            or AssistanceRequestStatus.Approved
            or AssistanceRequestStatus.Assigned
            or AssistanceRequestStatus.InProgress
            or AssistanceRequestStatus.Fulfilled;
    }
}