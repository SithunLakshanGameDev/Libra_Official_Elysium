using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.AssistanceRequests;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Contracts.Common;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace Elysium.Assistance.Application.AssistanceRequests.Services;

public sealed class AssistanceRequestService
    : IAssistanceRequestService
{
    private readonly IAssistanceRequestRepository _repository;
    private readonly ILogger<AssistanceRequestService> _logger;

    private readonly IIntegrationEventSerializer _eventSerializer;

    public AssistanceRequestService(IAssistanceRequestRepository repository,ILogger<AssistanceRequestService> logger,IIntegrationEventSerializer eventSerializer)
    {
        _repository = repository;
        _logger = logger;
        _eventSerializer = eventSerializer;
    }

    public async Task<SubmissionResult> SubmitAsync(
        SubmitAssistanceRequestRequest request,
        Guid requesterUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (requesterUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Requester user ID is required.",
                nameof(requesterUserId));
        }

        var crisisExists =
            await _repository.CrisisExistsAsync(
                request.CrisisId,
                cancellationToken);

        if (!crisisExists)
        {
            return SubmissionResult.Failed(
                SubmissionFailure.CrisisNotFound);
        }

        if (request.OperationalAreaId.HasValue)
        {
            var belongsToCrisis =
                await _repository
                    .OperationalAreaBelongsToCrisisAsync(
                        request.OperationalAreaId.Value,
                        request.CrisisId,
                        cancellationToken);

            if (!belongsToCrisis)
            {
                return SubmissionResult.Failed(
                    SubmissionFailure
                        .OperationalAreaDoesNotBelongToCrisis);
            }
        }

        var referenceNumber =
            await GenerateUniqueReferenceNumberAsync(
                cancellationToken);

        var assistanceRequest = new AssistanceRequest(
            request.CrisisId,
            requesterUserId,
            referenceNumber,
            request.RequestType,
            request.Description,
            request.PeopleAffected,
            request.OperationalAreaId);

        var initialHistory =
            new AssistanceRequestStatusHistory(
                assistanceRequest.Id,
                AssistanceRequestStatus.Submitted,
                AssistanceRequestStatus.Submitted,
                requesterUserId,
                "Assistance request submitted.");

        _repository.AddRequest(assistanceRequest);
        _repository.AddStatusHistory(initialHistory);

        if (request.Evidence is not null)
        {
            foreach (var evidenceRequest in request.Evidence)
            {
                var evidence = new EvidenceMetadata(
                    assistanceRequest.Id,
                    evidenceRequest.FileName,
                    evidenceRequest.ContentType,
                    evidenceRequest.FileSizeBytes,
                    evidenceRequest.StorageReference,
                    requesterUserId,
                    evidenceRequest.Description);

                _repository.AddEvidence(evidence);
            }
        }

        var payload = new AssistanceRequestSubmitted(
            assistanceRequest.Id,
            assistanceRequest.ReferenceNumber,
            assistanceRequest.CrisisId,
            assistanceRequest.OperationalAreaId,
            assistanceRequest.RequestType.ToString(),
            assistanceRequest.PeopleAffected,
            requesterUserId,
            assistanceRequest.SubmittedAtUtc);

        var correlationId =
    Guid.NewGuid();

        var envelope =
            new IntegrationEventEnvelope<
                AssistanceRequestSubmitted>(
                MessageId:
                    Guid.NewGuid(),
                EventType:
                    IntegrationEventNames
                        .AssistanceRequestSubmitted,
                EventVersion:
                    1,
                OccurredAtUtc:
                    assistanceRequest.SubmittedAtUtc,
                CorrelationId:
                    correlationId,
                CausationId:
                    correlationId,
                Producer:
                    IntegrationEventProducers
                        .AssistanceService,
                Payload:
                    payload);

        var payloadJson = _eventSerializer.Serialize(envelope);

        var outboxMessage =new OutboxMessage(
                eventId: envelope.MessageId,
                eventType: envelope.EventType,
                eventVersion: envelope.EventVersion,
                payloadJson: payloadJson,
                correlationId: envelope.CorrelationId.ToString(),
                producer: envelope.Producer,
                occurredAtUtc: envelope.OccurredAtUtc);

        _repository.AddOutboxMessage(outboxMessage);

        await _repository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Assistance request {RequestId} submitted with {EvidenceCount} evidence metadata records",
            assistanceRequest.Id,
            request.Evidence?.Count ?? 0);

        var response = new AssistanceRequestCreatedResponse(
                assistanceRequest.Id,
                assistanceRequest.ReferenceNumber);

        return SubmissionResult.Success(response);
    }

    public async Task<RequestDetailsResult> GetByIdAsync(Guid requestId, AssistanceRequestAccessContext accessContext, CancellationToken cancellationToken)
    {
        if (requestId == Guid.Empty)
        {
            return RequestDetailsResult.Failed(
                RequestDetailsFailure.NotFound);
        }

        ArgumentNullException.ThrowIfNull(accessContext);

        if (accessContext.UserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Current user ID is required.",
                nameof(accessContext));
        }

        var request = await _repository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            return RequestDetailsResult.Failed(
                RequestDetailsFailure.NotFound);
        }

        if (!accessContext.CanReadRequest(
                request.RequesterUserId,
                request.CrisisId,
                request.OperationalAreaId))
        {
            return RequestDetailsResult.Failed(
                RequestDetailsFailure.Forbidden);
        }

        var evidence = await _repository.GetEvidenceAsync(
            requestId,
            cancellationToken);

        var response = new AssistanceRequestDetailsResponse(
            request.Id,
            request.ReferenceNumber,
            request.CrisisId,
            request.OperationalAreaId,
            request.RequesterUserId,
            request.RequestType,
            request.Description,
            request.PeopleAffected,
            request.Status.ToString(),
            request.AssignedCoordinatorUserId,
            request.SubmittedAtUtc,
            request.UpdatedAtUtc,
            evidence
                .OrderBy(item => item.UploadedAtUtc)
                .Select(MapEvidence)
                .ToArray());

        return RequestDetailsResult.Success(response);
    }

    public async Task<
    PagedResponse<AssistanceRequestSummaryResponse>>
    ListAsync(
        ListAssistanceRequestsRequest request,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accessContext);

        if (accessContext.UserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Current user ID is required.",
                nameof(accessContext));
        }

        AssistanceRequestStatus? status = null;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            if (!Enum.TryParse<AssistanceRequestStatus>(
                    request.Status,
                    ignoreCase: true,
                    out var parsedStatus))
            {
                return new PagedResponse<
                    AssistanceRequestSummaryResponse>(
                    [],
                    request.PageNumber,
                    request.PageSize,
                    0,
                    0);
            }

            status = parsedStatus;
        }

        var result = await _repository.ListAsync(
            accessContext,
            request.PageNumber,
            request.PageSize,
            status,
            request.CrisisId,
            request.RequestType,
            cancellationToken);

        var items = result.Items
            .Select(item =>
                new AssistanceRequestSummaryResponse(
                    item.Id,
                    item.ReferenceNumber,
                    item.CrisisId,
                    item.RequestType,
                    item.PeopleAffected,
                    item.Status.ToString(),
                    item.SubmittedAtUtc))
            .ToArray();

        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(
                result.TotalCount /
                (double)request.PageSize);

        return new PagedResponse<
            AssistanceRequestSummaryResponse>(
                items,
                request.PageNumber,
                request.PageSize,
                result.TotalCount,
                totalPages);
    }

    private async Task<string>
        GenerateUniqueReferenceNumberAsync(
            CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var referenceNumber =
                AssistanceRequestReferenceGenerator.Generate();

            var exists =
                await _repository
                    .ReferenceNumberExistsAsync(
                        referenceNumber,
                        cancellationToken);

            if (!exists)
            {
                return referenceNumber;
            }
        }

        throw new InvalidOperationException(
            "A unique assistance request reference number " +
            "could not be generated.");
    }

    public async Task<RequestHistoryResult> GetHistoryAsync(
    Guid requestId,
    AssistanceRequestAccessContext accessContext,
    CancellationToken cancellationToken)
    {
        if (requestId == Guid.Empty)
        {
            return RequestHistoryResult.NotFound();
        }

        ArgumentNullException.ThrowIfNull(accessContext);

        if (accessContext.UserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Current user ID is required.",
                nameof(accessContext));
        }

        var request = await _repository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null
            || !accessContext.CanReadRequest(
                request.RequesterUserId,
                request.CrisisId,
                request.OperationalAreaId))
        {
            return RequestHistoryResult.NotFound();
        }

        var history = await _repository.GetStatusHistoryAsync(
            requestId,
            cancellationToken);

        var response = history
            .Select(item =>
                new AssistanceRequestStatusHistoryResponse(
                    item.Id,
                    item.AssistanceRequestId,
                    item.FromStatus.ToString(),
                    item.ToStatus.ToString(),
                    item.Reason,
                    item.ChangedByUserId,
                    item.ChangedAtUtc))
            .ToArray();

        return RequestHistoryResult.Success(response);
    }

    private static EvidenceMetadataResponse MapEvidence(
        EvidenceMetadata evidence)
    {
        return new EvidenceMetadataResponse(
            evidence.Id,
            evidence.FileName,
            evidence.ContentType,
            evidence.FileSizeBytes,
            evidence.StorageReference,
            evidence.Description,
            evidence.UploadedAtUtc);
    }
}