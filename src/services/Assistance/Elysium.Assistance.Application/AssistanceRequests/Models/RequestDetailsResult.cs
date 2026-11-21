using Elysium.Assistance.Contracts.AssistanceRequests;

namespace Elysium.Assistance.Application.AssistanceRequests.Models;

public enum RequestDetailsFailure
{
    None = 0,
    NotFound = 1,
    Forbidden = 2
}

public sealed record RequestDetailsResult(
    AssistanceRequestDetailsResponse? Response,
    RequestDetailsFailure Failure)
{
    public bool IsSuccess =>
        Failure == RequestDetailsFailure.None
        && Response is not null;

    public static RequestDetailsResult Success(
        AssistanceRequestDetailsResponse response)
    {
        return new RequestDetailsResult(
            response,
            RequestDetailsFailure.None);
    }

    public static RequestDetailsResult Failed(
        RequestDetailsFailure failure)
    {
        return new RequestDetailsResult(null, failure);
    }
}