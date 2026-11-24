using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using Microsoft.Data.SqlClient;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Infrastructure.AssistanceRequests;

public sealed class AssistanceRequestRepository
    : IAssistanceRequestRepository
{
    private readonly AssistanceDbContext _dbContext;

    public AssistanceRequestRepository(
        AssistanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> CrisisExistsAsync(
        Guid crisisId,
        CancellationToken cancellationToken)
    {
        return _dbContext.Crises
            .AsNoTracking()
            .AnyAsync(
                crisis => crisis.Id == crisisId,
                cancellationToken);
    }

    public Task<bool>
        OperationalAreaBelongsToCrisisAsync(
            Guid operationalAreaId,
            Guid crisisId,
            CancellationToken cancellationToken)
    {
        return _dbContext.OperationalAreas
            .AsNoTracking()
            .AnyAsync(
                area =>
                    area.Id == operationalAreaId
                    && area.CrisisId == crisisId,
                cancellationToken);
    }

    public Task<bool> ReferenceNumberExistsAsync(
        string referenceNumber,
        CancellationToken cancellationToken)
    {
        return _dbContext.AssistanceRequests
            .AsNoTracking()
            .AnyAsync(
                request =>
                    request.ReferenceNumber ==
                    referenceNumber,
                cancellationToken);
    }

    public Task<AssistanceRequest?> GetByIdAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return _dbContext.AssistanceRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(
                request => request.Id == requestId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<EvidenceMetadata>>
        GetEvidenceAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        return await _dbContext.EvidenceMetadata
            .AsNoTracking()
            .Where(evidence =>
                evidence.AssistanceRequestId == requestId)
            .OrderBy(evidence =>
                evidence.UploadedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<(
    IReadOnlyCollection<AssistanceRequest> Items,
    int TotalCount)> ListAsync(
        AssistanceRequestAccessContext accessContext,
        int pageNumber,
        int pageSize,
        AssistanceRequestStatus? status,
        Guid? crisisId,
        string? requestType,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accessContext);

        if (accessContext.UserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Current user ID is required.",
                nameof(accessContext));
        }

        var query = _dbContext.AssistanceRequests
            .AsNoTracking()
            .AsQueryable();

        if (!accessContext.CanReadAll)
        {
            var userId = accessContext.UserId;

            var permittedCrisisIds =
                accessContext.PermittedCrisisIds.ToArray();

            var permittedOperationalAreaIds =
                accessContext
                    .PermittedOperationalAreaIds
                    .ToArray();

            query = query.Where(request =>
                request.RequesterUserId == userId
                || permittedCrisisIds.Contains(
                    request.CrisisId)
                || (
                    request.OperationalAreaId.HasValue
                    && permittedOperationalAreaIds.Contains(
                        request.OperationalAreaId.Value)));
        }

        if (status.HasValue)
        {
            query = query.Where(request =>
                request.Status == status.Value);
        }

        if (crisisId.HasValue)
        {
            query = query.Where(request =>
                request.CrisisId == crisisId.Value);
        }

        if (!string.IsNullOrWhiteSpace(requestType))
        {
            var normalizedRequestType =
                requestType.Trim();

            query = query.Where(request =>
                request.RequestType ==
                normalizedRequestType);
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .OrderByDescending(request =>
                request.SubmittedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyCollection<
    AssistanceRequestStatusHistory>>
    GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return await _dbContext
            .AssistanceRequestStatusHistory
            .AsNoTracking()
            .Where(history =>
                history.AssistanceRequestId == requestId)
            .OrderBy(history =>
                history.ChangedAtUtc)
            .ThenBy(history =>
                history.Id)
            .ToArrayAsync(cancellationToken);
    }

    public Task<AssistanceRequest?> GetForUpdateAsync(
    Guid requestId,
    CancellationToken cancellationToken)
    {
        return _dbContext.AssistanceRequests
            .SingleOrDefaultAsync(
                request => request.Id == requestId,
                cancellationToken);
    }

    public void SetOriginalRowVersion(
        AssistanceRequest request,
        byte[] rowVersion)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(rowVersion);

        _dbContext.Entry(request)
            .Property(item => item.RowVersion)
            .OriginalValue = rowVersion;
    }

    public void AddRequest(AssistanceRequest request)
    {
        _dbContext.AssistanceRequests.Add(request);
    }

    public void AddStatusHistory(
        AssistanceRequestStatusHistory history)
    {
        _dbContext.AssistanceRequestStatusHistory
            .Add(history);
    }

    public void AddEvidence(EvidenceMetadata evidence)
    {
        _dbContext.EvidenceMetadata.Add(evidence);
    }

    public async Task<int> SaveChangesAsync(
    CancellationToken cancellationToken)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(
                "The assistance request was changed " +
                "by another operation.",
                exception);
        }
        catch (DbUpdateException exception)
            when (IsOpenEscalationConflict(exception))
        {
            throw new OpenEscalationConflictException(
                "The assistance request already has " +
                "an unresolved escalation.",
                exception);
        }
        catch (DbUpdateException exception)
            when (IsAiRecommendationConflict(exception))
        {
            throw new AiRecommendationConflictException(
                "The Intelligence recommendation has " +
                "already been captured.",
                exception);
        }
    }

    private static bool IsOpenEscalationConflict(
    DbUpdateException exception)
    {
        if (exception.InnerException
            is not SqlException sqlException)
        {
            return false;
        }

        var isUniqueViolation =
            sqlException.Number is 2601 or 2627;

        return isUniqueViolation
            && sqlException.Message.Contains(
                "UX_AssistanceRequestEscalations_OpenRequest",
                StringComparison.OrdinalIgnoreCase);
    }

    public Task<bool> HasOpenEscalationAsync(
    Guid requestId,
    CancellationToken cancellationToken)
    {
        return _dbContext.AssistanceRequestEscalations
            .AsNoTracking()
            .AnyAsync(
                escalation =>
                    escalation.AssistanceRequestId ==
                        requestId
                    && escalation.ResolvedAtUtc == null,
                cancellationToken);
    }

    public Task<AssistanceRequestEscalation?>
        GetEscalationForUpdateAsync(
            Guid requestId,
            Guid escalationId,
            CancellationToken cancellationToken)
    {
        return _dbContext.AssistanceRequestEscalations
            .SingleOrDefaultAsync(
                escalation =>
                    escalation.Id == escalationId
                    && escalation.AssistanceRequestId ==
                        requestId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<
        AssistanceRequestEscalation>>
        GetEscalationsAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        return await _dbContext
            .AssistanceRequestEscalations
            .AsNoTracking()
            .Where(escalation =>
                escalation.AssistanceRequestId ==
                    requestId)
            .OrderBy(escalation =>
                escalation.EscalatedAtUtc)
            .ThenBy(escalation => escalation.Id)
            .ToArrayAsync(cancellationToken);
    }

    public void AddEscalation(
        AssistanceRequestEscalation escalation)
    {
        ArgumentNullException.ThrowIfNull(escalation);

        _dbContext.AssistanceRequestEscalations.Add(
            escalation);
    }

    public Task<AssistanceRequestAiRecommendation?>
    GetAiRecommendationAsync(
        Guid requestId,
        Guid intelligenceRecommendationId,
        CancellationToken cancellationToken)
    {
        return _dbContext
            .AssistanceRequestAiRecommendations
            .AsNoTracking()
            .SingleOrDefaultAsync(
                recommendation =>
                    recommendation.AssistanceRequestId
                        == requestId
                    && recommendation
                        .IntelligenceRecommendationId
                        == intelligenceRecommendationId,
                cancellationToken);
    }

    public Task<AssistanceRequestAiReview?>
    GetLatestAiReviewAsync(
        Guid aiRecommendationSnapshotId,
        CancellationToken cancellationToken)
    {
        return _dbContext
            .AssistanceRequestAiReviews
            .AsNoTracking()
            .Where(review =>
                review.AiRecommendationSnapshotId
                    == aiRecommendationSnapshotId)
            .OrderByDescending(review =>
                review.ReviewSequence)
            .FirstOrDefaultAsync(
                cancellationToken);
    }

    public async Task<
    IReadOnlyCollection<AssistanceRequestAiReview>>
    GetAiReviewsAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return await _dbContext
            .AssistanceRequestAiReviews
            .AsNoTracking()
            .Where(review =>
                review.AssistanceRequestId == requestId)
            .OrderBy(review =>
                review.ReviewedAtUtc)
            .ThenBy(review =>
                review.ReviewSequence)
            .ThenBy(review =>
                review.Id)
            .ToArrayAsync(cancellationToken);
    }

    public void AddAiRecommendation(
    AssistanceRequestAiRecommendation recommendation)
    {
        ArgumentNullException.ThrowIfNull(
            recommendation);

        _dbContext
            .AssistanceRequestAiRecommendations
            .Add(recommendation);
    }

    public void AddAiReview(
    AssistanceRequestAiReview review)
    {
        ArgumentNullException.ThrowIfNull(review);

        _dbContext
            .AssistanceRequestAiReviews
            .Add(review);
    }

    private static bool IsAiRecommendationConflict(
    DbUpdateException exception)
    {
        if (exception.InnerException
            is not SqlException sqlException)
        {
            return false;
        }

        var isUniqueViolation =
            sqlException.Number is 2601 or 2627;

        return isUniqueViolation
            && sqlException.Message.Contains(
                "IX_AssistanceRequestAiRecommendations_" +
                "IntelligenceRecommendationId",
                StringComparison.OrdinalIgnoreCase);
    }

    public void AddOutboxMessage(
    OutboxMessage outboxMessage)
    {
        ArgumentNullException.ThrowIfNull(
            outboxMessage);

        _dbContext.OutboxMessages.Add(
            outboxMessage);
    }

    public async Task<
    IReadOnlyCollection<OutboxMessage>>
    GetPendingOutboxMessagesAsync(
        int maximumCount,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OutboxMessages
            .Where(message =>
                !message.PublishedAtUtc.HasValue)
            .OrderBy(message =>
                message.OccurredAtUtc)
            .ThenBy(message =>
                message.Id)
            .Take(maximumCount)
            .ToListAsync(cancellationToken);
    }

    public void UpdateOutboxMessage(
    OutboxMessage message)
    {
        _dbContext.OutboxMessages.Update(
            message);
    }

    public async Task<InboxMessage?> GetInboxMessageAsync(
    Guid messageId,
    string consumerName,
    CancellationToken cancellationToken)
    {
        return await _dbContext.InboxMessages.SingleOrDefaultAsync(
                item =>item.MessageId == messageId && item.ConsumerName == consumerName,cancellationToken);
    }

    public void AddInboxMessage(
        InboxMessage inboxMessage)
    {
        _dbContext.InboxMessages.Add(inboxMessage);
    }
}