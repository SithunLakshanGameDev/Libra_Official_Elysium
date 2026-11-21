using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Application.AssistanceRequests.Escalations;

public sealed record AssistanceRequestEscalationListResult(
    IReadOnlyCollection<
        AssistanceRequestEscalationResponse>? Items,
    bool IsNotFound)
{
    public bool IsSuccess =>
        !IsNotFound && Items is not null;

    public static AssistanceRequestEscalationListResult Success(
        IReadOnlyCollection<
            AssistanceRequestEscalationResponse> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return new AssistanceRequestEscalationListResult(
            items,
            IsNotFound: false);
    }

    public static AssistanceRequestEscalationListResult
        NotFound()
    {
        return new AssistanceRequestEscalationListResult(
            null,
            IsNotFound: true);
    }
}