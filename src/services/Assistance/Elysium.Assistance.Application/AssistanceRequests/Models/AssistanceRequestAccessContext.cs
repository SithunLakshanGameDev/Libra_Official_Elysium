using System.Diagnostics.CodeAnalysis;
using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Application.AssistanceRequests.Models;

public sealed record AssistanceRequestAccessContext(Guid UserId, bool CanReadAll, IReadOnlySet<Guid> PermittedCrisisIds, IReadOnlySet<Guid> PermittedOperationalAreaIds)
{
    /// <summary>
    /// True when the request exists and the caller may read it.
    /// </summary>
    public bool CanRead([NotNullWhen(true)] AssistanceRequest? request)
    {
        return request is not null
            && CanReadRequest(
                request.RequesterUserId,
                request.CrisisId,
                request.OperationalAreaId);
    }

    public bool CanReadRequest(
        Guid? requesterUserId,
        Guid crisisId,
        Guid? operationalAreaId)
    {
        if ((requesterUserId.HasValue && requesterUserId.Value == UserId)
            || CanReadAll)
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