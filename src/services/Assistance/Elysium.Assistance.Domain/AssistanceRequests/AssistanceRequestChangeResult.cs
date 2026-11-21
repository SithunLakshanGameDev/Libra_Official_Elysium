namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed record AssistanceRequestChangeResult(
    bool IsSuccess,
    AssistanceRequestStatusHistory? History,
    string? Error)
{
    public static AssistanceRequestChangeResult Succeeded(
        AssistanceRequestStatusHistory history)
    {
        ArgumentNullException.ThrowIfNull(history);

        return new AssistanceRequestChangeResult(
            IsSuccess: true,
            History: history,
            Error: null);
    }

    public static AssistanceRequestChangeResult Failed(
        string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            throw new ArgumentException(
                "An error message is required.",
                nameof(error));
        }

        return new AssistanceRequestChangeResult(
            IsSuccess: false,
            History: null,
            Error: error);
    }
}