using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Application.AssistanceRequests.Escalations;

public enum AssistanceRequestEscalationFailure
{
    None = 0,
    NotFound = 1,
    InvalidOperation = 2,
    Conflict = 3
}

public sealed record AssistanceRequestEscalationResult(
    AssistanceRequestEscalationResponse? Response,
    AssistanceRequestEscalationFailure Failure,
    string? Error)
{
    public bool IsSuccess =>
        Failure == AssistanceRequestEscalationFailure.None
        && Response is not null;

    public static AssistanceRequestEscalationResult Success(
        AssistanceRequestEscalationResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new AssistanceRequestEscalationResult(
            response,
            AssistanceRequestEscalationFailure.None,
            null);
    }

    public static AssistanceRequestEscalationResult Failed(
        AssistanceRequestEscalationFailure failure,
        string? error = null)
    {
        if (failure == AssistanceRequestEscalationFailure.None)
        {
            throw new ArgumentException(
                "A failure result requires a failure type.",
                nameof(failure));
        }

        return new AssistanceRequestEscalationResult(
            null,
            failure,
            error);
    }
}