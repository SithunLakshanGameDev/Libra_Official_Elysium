using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

internal sealed class FakeAssistanceRequestRepository
    : IAssistanceRequestRepository
{
    public bool CrisisExists { get; set; } = true;

    public bool AreaBelongsToCrisis { get; set; } = true;

    public List<AssistanceRequest> Requests { get; } = [];

    public List<AssistanceRequestStatusHistory>
        History
    { get; } = [];

    public List<EvidenceMetadata> Evidence { get; } = [];

    public Task<bool> CrisisExistsAsync(
        Guid crisisId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(CrisisExists);
    }

    public Task<bool>
        OperationalAreaBelongsToCrisisAsync(
            Guid operationalAreaId,
            Guid crisisId,
            CancellationToken cancellationToken)
    {
        return Task.FromResult(AreaBelongsToCrisis);
    }

    public Task<bool> ReferenceNumberExistsAsync(
        string referenceNumber,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Requests.Any(request =>
                request.ReferenceNumber ==
                referenceNumber));
    }

    public Task<AssistanceRequest?> GetByIdAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Requests.SingleOrDefault(request =>
                request.Id == requestId));
    }

    public Task<IReadOnlyCollection<EvidenceMetadata>>
        GetEvidenceAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        IReadOnlyCollection<EvidenceMetadata> evidence =
            Evidence
                .Where(item =>
                    item.AssistanceRequestId ==
                    requestId)
                .ToArray();

        return Task.FromResult(evidence);
    }

    public Task<(
        IReadOnlyCollection<AssistanceRequest> Items,
        int TotalCount)> ListAsync(
            Guid currentUserId,
            bool canReadAll,
            int pageNumber,
            int pageSize,
            AssistanceRequestStatus? status,
            Guid? crisisId,
            string? requestType,
            CancellationToken cancellationToken)
    {
        var query = Requests.AsEnumerable();

        if (!canReadAll)
        {
            query = query.Where(request =>
                request.RequesterUserId ==
                currentUserId);
        }

        if (status.HasValue)
        {
            query = query.Where(request =>
                request.Status == status.Value);
        }

        if (crisisId.HasValue)
        {
            query = query.Where(request =>
                request.CrisisId ==
                crisisId.Value);
        }

        if (!string.IsNullOrWhiteSpace(requestType))
        {
            query = query.Where(request =>
                request.RequestType ==
                requestType.Trim());
        }

        var totalCount = query.Count();

        IReadOnlyCollection<AssistanceRequest> items =
            query
                .OrderByDescending(request =>
                    request.SubmittedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToArray();

        return Task.FromResult((items, totalCount));
    }

    public void AddRequest(AssistanceRequest request)
    {
        Requests.Add(request);
    }

    public void AddStatusHistory(
        AssistanceRequestStatusHistory history)
    {
        History.Add(history);
    }

    public void AddEvidence(EvidenceMetadata evidence)
    {
        Evidence.Add(evidence);
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        return Task.FromResult(1);
    }
}