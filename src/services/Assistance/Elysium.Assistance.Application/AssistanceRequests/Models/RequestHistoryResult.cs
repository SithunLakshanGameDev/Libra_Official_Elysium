using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

namespace Elysium.Assistance.Application.AssistanceRequests.Models;

public enum RequestHistoryFailure
{
    None = 0,
    NotFound = 1
}

public sealed record RequestHistoryResult(
    IReadOnlyCollection<
        AssistanceRequestStatusHistoryResponse>? Items,
    RequestHistoryFailure Failure)
{
    public bool IsSuccess =>
        Failure == RequestHistoryFailure.None
        && Items is not null;

    public static RequestHistoryResult Success(
        IReadOnlyCollection<
            AssistanceRequestStatusHistoryResponse> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return new RequestHistoryResult(
            items,
            RequestHistoryFailure.None);
    }

    public static RequestHistoryResult NotFound()
    {
        return new RequestHistoryResult(
            null,
            RequestHistoryFailure.NotFound);
    }
}