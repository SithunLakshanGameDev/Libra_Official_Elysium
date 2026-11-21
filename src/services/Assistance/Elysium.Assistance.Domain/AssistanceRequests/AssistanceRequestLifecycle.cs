namespace Elysium.Assistance.Domain.AssistanceRequests;

public static class AssistanceRequestLifecycle
{
    public static AssistanceRequestTransitionResult Evaluate(
        AssistanceRequestStatus currentStatus,
        AssistanceRequestStatus targetStatus)
    {
        return (currentStatus, targetStatus) switch
        {
            (
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.UnderReview
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.AwaitingHumanDecision
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.Rejected
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.UnderReview,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Approved
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Rejected
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.AwaitingHumanDecision,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.Approved,
                AssistanceRequestStatus.Assigned
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.Approved,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.InProgress
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.Approved
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.Assigned,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Fulfilled
            ) => AssistanceRequestTransitionResult.Allowed(),

            (
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Assigned
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.InProgress,
                AssistanceRequestStatus.Cancelled
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.Fulfilled,
                AssistanceRequestStatus.Closed
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            (
                AssistanceRequestStatus.Fulfilled,
                AssistanceRequestStatus.InProgress
            ) => AssistanceRequestTransitionResult.Allowed(
                reasonRequired: true),

            _ => AssistanceRequestTransitionResult.Rejected(
                currentStatus,
                targetStatus)
        };
    }

    public static bool IsTerminal(
        AssistanceRequestStatus status)
    {
        return status is
            AssistanceRequestStatus.Rejected
            or AssistanceRequestStatus.Closed
            or AssistanceRequestStatus.Cancelled;
    }
}