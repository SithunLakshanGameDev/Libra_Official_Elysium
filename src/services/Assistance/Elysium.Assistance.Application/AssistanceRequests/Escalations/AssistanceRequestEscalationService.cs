using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Application.AssistanceRequests.Escalations;

public sealed class AssistanceRequestEscalationService
    : IAssistanceRequestEscalationService
{
    private readonly IAssistanceRequestRepository
        _repository;

    public AssistanceRequestEscalationService(
        IAssistanceRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<AssistanceRequestEscalationResult>
        CreateAsync(
            Guid requestId,
            CreateAssistanceRequestEscalationRequest request,
            Guid actorUserId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateActor(actorUserId);
        ArgumentNullException.ThrowIfNull(accessContext);

        var assistanceRequest =
            await _repository.GetByIdAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .NotFound);
        }

        if (!AssistanceRequestEscalationPolicy
                .CanEscalate(
                    assistanceRequest.Status))
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .InvalidOperation,
                    $"A request in " +
                    $"{assistanceRequest.Status} status " +
                    "cannot be escalated.");
        }

        if (!Enum.TryParse<EscalationPriority>(
                request.Priority,
                ignoreCase: true,
                out var priority)
            || !Enum.IsDefined(priority))
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .InvalidOperation,
                    "Escalation priority must be " +
                    "High or Critical.");
        }

        var hasOpenEscalation =
            await _repository.HasOpenEscalationAsync(
                requestId,
                cancellationToken);

        if (hasOpenEscalation)
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .Conflict,
                    "The assistance request already has " +
                    "an unresolved escalation.");
        }

        var escalation =
            new AssistanceRequestEscalation(
                requestId,
                priority,
                request.Reason,
                actorUserId,
                DateTime.UtcNow);

        _repository.AddEscalation(escalation);

        try
        {
            await _repository.SaveChangesAsync(
                cancellationToken);
        }
        catch (OpenEscalationConflictException)
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .Conflict,
                    "The assistance request already has " +
                    "an unresolved escalation.");
        }

        return AssistanceRequestEscalationResult.Success(
            MapResponse(escalation));
    }

    public async Task<AssistanceRequestEscalationResult>
        ResolveAsync(
            Guid requestId,
            Guid escalationId,
            ResolveAssistanceRequestEscalationRequest request,
            Guid actorUserId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateActor(actorUserId);
        ArgumentNullException.ThrowIfNull(accessContext);

        var assistanceRequest =
            await _repository.GetByIdAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .NotFound);
        }

        var escalation =
            await _repository.GetEscalationForUpdateAsync(
                requestId,
                escalationId,
                cancellationToken);

        if (escalation is null)
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .NotFound);
        }

        if (escalation.IsResolved)
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .InvalidOperation,
                    "The escalation has already been resolved.");
        }

        try
        {
            escalation.Resolve(
                actorUserId,
                request.Resolution,
                DateTime.UtcNow);
        }
        catch (InvalidOperationException exception)
        {
            return AssistanceRequestEscalationResult
                .Failed(
                    AssistanceRequestEscalationFailure
                        .InvalidOperation,
                    exception.Message);
        }

        await _repository.SaveChangesAsync(
            cancellationToken);

        return AssistanceRequestEscalationResult.Success(
            MapResponse(escalation));
    }

    public async Task<
        AssistanceRequestEscalationListResult>
        ListAsync(
            Guid requestId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accessContext);

        var assistanceRequest =
            await _repository.GetByIdAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AssistanceRequestEscalationListResult
                .NotFound();
        }

        var escalations =
            await _repository.GetEscalationsAsync(
                requestId,
                cancellationToken);

        var response = escalations
            .Select(MapResponse)
            .ToArray();

        return AssistanceRequestEscalationListResult
            .Success(response);
    }

    private static AssistanceRequestEscalationResponse
        MapResponse(
            AssistanceRequestEscalation escalation)
    {
        return new AssistanceRequestEscalationResponse(
            escalation.Id,
            escalation.AssistanceRequestId,
            escalation.Priority.ToString(),
            escalation.Reason,
            escalation.EscalatedByUserId,
            escalation.EscalatedAtUtc,
            escalation.ResolvedByUserId,
            escalation.ResolvedAtUtc,
            escalation.Resolution,
            escalation.IsResolved);
    }

    private static void ValidateActor(
        Guid actorUserId)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }
    }
}