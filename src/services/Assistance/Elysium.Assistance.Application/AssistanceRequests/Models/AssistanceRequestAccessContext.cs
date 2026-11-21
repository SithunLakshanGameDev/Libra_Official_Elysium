namespace Elysium.Assistance.Application.AssistanceRequests.Models;

public sealed record AssistanceRequestAccessContext(Guid UserId, bool CanReadAll, IReadOnlySet<Guid> PermittedCrisisIds, IReadOnlySet<Guid> PermittedOperationalAreaIds)
{
    public bool CanReadRequest(
        Guid requesterUserId,
        Guid crisisId,
        Guid? operationalAreaId)
    {
        if (requesterUserId == UserId || CanReadAll)
        {
            return true;
        }

        if (PermittedCrisisIds.Contains(crisisId))
        {
            return true;
        }

        return operationalAreaId.HasValue
            && PermittedOperationalAreaIds.Contains(
                operationalAreaId.Value);
    }
}