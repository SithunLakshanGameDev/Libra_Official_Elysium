namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed record AssistanceRequestTransitionResult(
    bool IsAllowed,
    bool ReasonRequired,
    string? Error)
{
    public static AssistanceRequestTransitionResult Allowed(
        bool reasonRequired = false)
    {
        return new AssistanceRequestTransitionResult(
            IsAllowed: true,
            ReasonRequired: reasonRequired,
            Error: null);
    }

    public static AssistanceRequestTransitionResult Rejected(
        AssistanceRequestStatus currentStatus,
        AssistanceRequestStatus targetStatus)
    {
        return new AssistanceRequestTransitionResult(
            IsAllowed: false,
            ReasonRequired: false,
            Error:
                $"A request in {currentStatus} status cannot " +
                $"transition to {targetStatus}.");
    }
}