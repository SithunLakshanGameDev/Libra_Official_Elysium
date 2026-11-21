using Elysium.Assistance.Contracts.AssistanceRequests;

namespace Elysium.Assistance.Application.AssistanceRequests.Models;

public enum SubmissionFailure
{
    None = 0,
    CrisisNotFound = 1,
    OperationalAreaNotFound = 2,
    OperationalAreaDoesNotBelongToCrisis = 3
}

public sealed record SubmissionResult(
    AssistanceRequestCreatedResponse? Response,
    SubmissionFailure Failure)
{
    public bool IsSuccess =>
        Failure == SubmissionFailure.None
        && Response is not null;

    public static SubmissionResult Success(
        AssistanceRequestCreatedResponse response)
    {
        return new SubmissionResult(
            response,
            SubmissionFailure.None);
    }

    public static SubmissionResult Failed(
        SubmissionFailure failure)
    {
        return new SubmissionResult(null, failure);
    }
}