using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Application.AssistanceRequests.Lifecycle;

public sealed class AssistanceRequestLifecycleService
    : IAssistanceRequestLifecycleService
{
    private readonly IAssistanceRequestRepository _repository;

    public AssistanceRequestLifecycleService(
        IAssistanceRequestRepository repository)
    {
        _repository = repository;
    }

    public Task<AssistanceRequestLifecycleResult> AssignAsync(
        Guid requestId,
        AssignAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ExecuteAsync(
            requestId,
            request.RowVersion,
            actorUserId,
            accessContext,
            entity => entity.AssignCoordinator(
                request.CoordinatorUserId,
                actorUserId,
                request.Reason,
                DateTime.UtcNow),
            cancellationToken);
    }

    public Task<AssistanceRequestLifecycleResult> UnassignAsync(
        Guid requestId,
        UnassignAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ExecuteAsync(
            requestId,
            request.RowVersion,
            actorUserId,
            accessContext,
            entity => entity.UnassignCoordinator(
                actorUserId,
                request.Reason,
                DateTime.UtcNow),
            cancellationToken);
    }

    public Task<AssistanceRequestLifecycleResult> TransitionAsync(
        Guid requestId,
        TransitionAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.TryParse<AssistanceRequestStatus>(
                request.TargetStatus,
                ignoreCase: true,
                out var targetStatus))
        {
            return Task.FromResult(
                AssistanceRequestLifecycleResult.Failed(
                    AssistanceRequestLifecycleFailure
                        .InvalidOperation,
                    "The requested status is invalid."));
        }

        return ExecuteAsync(
            requestId,
            request.RowVersion,
            actorUserId,
            accessContext,
            entity => entity.TransitionTo(
                targetStatus,
                actorUserId,
                request.Reason,
                DateTime.UtcNow),
            cancellationToken);
    }

    public Task<AssistanceRequestLifecycleResult> CloseAsync(
        Guid requestId,
        CloseAssistanceRequestRequest request,
        Guid actorUserId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ExecuteAsync(
            requestId,
            request.RowVersion,
            actorUserId,
            accessContext,
            entity => entity.Close(
                actorUserId,
                request.ClosureReason,
                DateTime.UtcNow),
            cancellationToken);
    }

    private async Task<AssistanceRequestLifecycleResult>
        ExecuteAsync(
            Guid requestId,
            string encodedRowVersion,
            Guid actorUserId,
            AssistanceRequestAccessContext accessContext,
            Func<AssistanceRequest,
                AssistanceRequestChangeResult> operation,
            CancellationToken cancellationToken)
    {
        if (requestId == Guid.Empty)
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure.NotFound);
        }

        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(actorUserId));
        }

        ArgumentNullException.ThrowIfNull(accessContext);

        var entity = await _repository.GetForUpdateAsync(
            requestId,
            cancellationToken);

        if (entity is null
            || !accessContext.CanReadRequest(
                entity.RequesterUserId,
                entity.CrisisId,
                entity.OperationalAreaId))
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure.NotFound);
        }

        byte[] rowVersion;

        try
        {
            rowVersion = Convert.FromBase64String(
                encodedRowVersion);
        }
        catch (FormatException)
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure
                    .InvalidOperation,
                "Row version must be a valid Base64 value.");
        }

        if (rowVersion.Length == 0)
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure
                    .InvalidOperation,
                "Row version cannot be empty.");
        }

        _repository.SetOriginalRowVersion(
            entity,
            rowVersion);

        var change = operation(entity);

        if (!change.IsSuccess || change.History is null)
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure
                    .InvalidOperation,
                change.Error);
        }

        _repository.AddStatusHistory(change.History);

        try
        {
            await _repository.SaveChangesAsync(
                cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return AssistanceRequestLifecycleResult.Failed(
                AssistanceRequestLifecycleFailure
                    .ConcurrencyConflict,
                "The assistance request has changed. " +
                "Reload it and retry.");
        }

        return AssistanceRequestLifecycleResult.Success(
            MapResponse(entity));
    }

    private static AssistanceRequestLifecycleResponse MapResponse(
        AssistanceRequest request)
    {
        return new AssistanceRequestLifecycleResponse(
            request.Id,
            request.Status.ToString(),
            request.AssignedCoordinatorUserId,
            request.ClosedByUserId,
            request.ClosedAtUtc,
            request.ClosureReason,
            Convert.ToBase64String(request.RowVersion));
    }
}