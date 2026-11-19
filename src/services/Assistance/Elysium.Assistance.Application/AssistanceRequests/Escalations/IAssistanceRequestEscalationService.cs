using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Application.AssistanceRequests.Escalations;

public interface IAssistanceRequestEscalationService
{
    Task<AssistanceRequestEscalationResult> CreateAsync(
        Guid requestId,
        CreateAssistanceRequestEscalationRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestEscalationResult> ResolveAsync(
        Guid requestId,
        Guid escalationId,
        ResolveAssistanceRequestEscalationRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestEscalationListResult> ListAsync(
        Guid requestId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);
}