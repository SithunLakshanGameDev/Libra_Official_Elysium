using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

namespace Elysium.Assistance.Application.AssistanceRequests.Lifecycle;

public interface IAssistanceRequestLifecycleService
{
    Task<AssistanceRequestLifecycleResult> AssignAsync(
        Guid requestId,
        AssignAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestLifecycleResult> UnassignAsync(
        Guid requestId,
        UnassignAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestLifecycleResult> TransitionAsync(
        Guid requestId,
        TransitionAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestLifecycleResult> CloseAsync(
        Guid requestId,
        CloseAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);
}