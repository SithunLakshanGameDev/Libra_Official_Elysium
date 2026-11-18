using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

namespace Elysium.Assistance.Application.AssistanceRequests.Lifecycle;

public enum AssistanceRequestLifecycleFailure
{
    None = 0,
    NotFound = 1,
    InvalidOperation = 2,
    ConcurrencyConflict = 3
}

public sealed record AssistanceRequestLifecycleResult(
    AssistanceRequestLifecycleResponse? Response,
    AssistanceRequestLifecycleFailure Failure,
    string? Error)
{
    public bool IsSuccess =>
        Failure == AssistanceRequestLifecycleFailure.None
        && Response is not null;

    public static AssistanceRequestLifecycleResult Success(
        AssistanceRequestLifecycleResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new AssistanceRequestLifecycleResult(
            response,
            AssistanceRequestLifecycleFailure.None,
            null);
    }

    public static AssistanceRequestLifecycleResult Failed(
        AssistanceRequestLifecycleFailure failure,
        string? error = null)
    {
        if (failure == AssistanceRequestLifecycleFailure.None)
        {
            throw new ArgumentException(
                "A failure result requires a failure type.",
                nameof(failure));
        }

        return new AssistanceRequestLifecycleResult(
            null,
            failure,
            error);
    }
}