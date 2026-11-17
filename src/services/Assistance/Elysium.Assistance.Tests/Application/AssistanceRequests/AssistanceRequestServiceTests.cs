using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Contracts.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests;
using Microsoft.Extensions.Logging.Abstractions;


namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class AssistanceRequestServiceTests
{
    [Fact]
    public async Task SubmitAsync_WithValidRequest_CreatesRequestHistoryAndEvidence()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var service = CreateService(repository);
        var requesterUserId = Guid.NewGuid();

        var request = CreateSubmissionRequest(
            evidence:
            [
                new EvidenceMetadataRequest(
                    "medical-report.pdf",
                    "application/pdf",
                    2048,
                    "evidence/requests/medical-report.pdf",
                    "Medical report supplied by requester.")
            ]);

        // Act
        var result = await service.SubmitAsync(
            request,
            requesterUserId,
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubmissionFailure.None, result.Failure);
        Assert.NotNull(result.Response);
        Assert.NotEqual(Guid.Empty, result.Response.Id);
        Assert.False(
            string.IsNullOrWhiteSpace(
                result.Response.ReferenceNumber));

        var savedRequest = Assert.Single(repository.Requests);

        Assert.Equal(
            result.Response.Id,
            savedRequest.Id);

        Assert.Equal(
            requesterUserId,
            savedRequest.RequesterUserId);

        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            savedRequest.Status);

        var history = Assert.Single(repository.History);

        Assert.Equal(savedRequest.Id, history.AssistanceRequestId);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            history.FromStatus);
        Assert.Equal(
            AssistanceRequestStatus.Submitted,
            history.ToStatus);
        Assert.Equal(requesterUserId, history.ChangedByUserId);

        var evidence = Assert.Single(repository.Evidence);

        Assert.Equal(savedRequest.Id, evidence.AssistanceRequestId);
        Assert.Equal(requesterUserId, evidence.UploadedByUserId);
        Assert.Equal("medical-report.pdf", evidence.FileName);
        Assert.Equal("application/pdf", evidence.ContentType);
        Assert.Equal(2048, evidence.FileSizeBytes);
    }

    [Fact]
    public async Task SubmitAsync_WhenCrisisDoesNotExist_ReturnsCrisisNotFound()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository
        {
            CrisisExists = false
        };

        var service = CreateService(repository);

        // Act
        var result = await service.SubmitAsync(
            CreateSubmissionRequest(),
            Guid.NewGuid(),
            CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(
            SubmissionFailure.CrisisNotFound,
            result.Failure);
        Assert.Null(result.Response);
        Assert.Empty(repository.Requests);
        Assert.Empty(repository.History);
        Assert.Empty(repository.Evidence);
    }

    [Fact]
    public async Task SubmitAsync_WhenAreaDoesNotBelongToCrisis_ReturnsFailure()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository
        {
            AreaBelongsToCrisis = false
        };

        var service = CreateService(repository);

        var request = CreateSubmissionRequest(
            operationalAreaId: Guid.NewGuid());

        // Act
        var result = await service.SubmitAsync(
            request,
            Guid.NewGuid(),
            CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(
            SubmissionFailure
                .OperationalAreaDoesNotBelongToCrisis,
            result.Failure);
        Assert.Null(result.Response);
        Assert.Empty(repository.Requests);
        Assert.Empty(repository.History);
        Assert.Empty(repository.Evidence);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCallerOwnsRequest_ReturnsDetails()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var ownerUserId = Guid.NewGuid();

        var request = CreateDomainRequest(
            requesterUserId: ownerUserId);

        repository.Requests.Add(request);
        repository.Evidence.Add(
            CreateEvidence(
                request.Id,
                ownerUserId));

        var service = CreateService(repository);

        // Act
        var result = await service.GetByIdAsync(
            request.Id,
            OwnerOnlyAccess(ownerUserId),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(
            RequestDetailsFailure.None,
            result.Failure);
        Assert.NotNull(result.Response);

        Assert.Equal(request.Id, result.Response.Id);
        Assert.Equal(
            ownerUserId,
            result.Response.RequesterUserId);
        Assert.Equal(
            request.ReferenceNumber,
            result.Response.ReferenceNumber);
        Assert.Single(result.Response.Evidence);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCallerIsNotOwnerAndCannotReadAll_ReturnsForbidden()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var ownerUserId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var request = CreateDomainRequest(
            requesterUserId: ownerUserId);

        repository.Requests.Add(request);

        var service = CreateService(repository);

        // Act
        var result = await service.GetByIdAsync(
            request.Id,
            OwnerOnlyAccess(currentUserId),
            CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(
            RequestDetailsFailure.Forbidden,
            result.Failure);
        Assert.Null(result.Response);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCallerCanReadAll_ReturnsOtherUsersRequest()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var ownerUserId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        var request = CreateDomainRequest(
            requesterUserId: ownerUserId);

        repository.Requests.Add(request);

        var service = CreateService(repository);

        // Act
        var result = await service.GetByIdAsync(
            request.Id,
            ReadAllAccess(currentUserId),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(
            RequestDetailsFailure.None,
            result.Failure);
        Assert.NotNull(result.Response);
        Assert.Equal(request.Id, result.Response.Id);
        Assert.Equal(
            ownerUserId,
            result.Response.RequesterUserId);
    }

    [Fact]
    public async Task ListAsync_WhenCallerCannotReadAll_ReturnsOnlyOwnedRequests()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var currentUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        repository.Requests.Add(
            CreateDomainRequest(
                requesterUserId: currentUserId,
                referenceNumber: "AST-OWNED-001"));

        repository.Requests.Add(
            CreateDomainRequest(
                requesterUserId: currentUserId,
                referenceNumber: "AST-OWNED-002"));

        repository.Requests.Add(
            CreateDomainRequest(
                requesterUserId: otherUserId,
                referenceNumber: "AST-OTHER-001"));

        var service = CreateService(repository);
        var query = new ListAssistanceRequestsRequest();

        // Act
        var result = await service.ListAsync(
            query,
            OwnerOnlyAccess(currentUserId),
            CancellationToken.None);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);

        Assert.All(
            result.Items,
            item => Assert.StartsWith(
                "AST-OWNED-",
                item.ReferenceNumber));
    }

    [Fact]
    public async Task ListAsync_WhenCallerCanReadAll_ReturnsOtherUsersRequests()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var currentUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        repository.Requests.Add(
            CreateDomainRequest(
                requesterUserId: currentUserId,
                referenceNumber: "AST-OWNED-001"));

        repository.Requests.Add(
            CreateDomainRequest(
                requesterUserId: otherUserId,
                referenceNumber: "AST-OTHER-001"));

        var service = CreateService(repository);
        var query = new ListAssistanceRequestsRequest();

        // Act
        var result = await service.ListAsync(
            query,
            ReadAllAccess(currentUserId),
            CancellationToken.None);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);

        Assert.Contains(
            result.Items,
            item =>
                item.ReferenceNumber == "AST-OWNED-001");

        Assert.Contains(
            result.Items,
            item =>
                item.ReferenceNumber == "AST-OTHER-001");
    }

    [Fact]
    public async Task ListAsync_WithMultiplePages_CalculatesTotalPages()
    {
        // Arrange
        var repository = new FakeAssistanceRequestRepository();
        var currentUserId = Guid.NewGuid();

        for (var index = 1; index <= 5; index++)
        {
            repository.Requests.Add(
                CreateDomainRequest(
                    requesterUserId: currentUserId,
                    referenceNumber:
                        $"AST-PAGE-{index:D3}"));
        }

        var service = CreateService(repository);

        var query = new ListAssistanceRequestsRequest(
            PageNumber: 1,
            PageSize: 2);

        // Act
        var result = await service.ListAsync(
            query,
            OwnerOnlyAccess(currentUserId),
            CancellationToken.None);

        // Assert
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.Items.Count);
    }

    private static SubmitAssistanceRequestRequest
        CreateSubmissionRequest(
            Guid? operationalAreaId = null,
            IReadOnlyCollection<EvidenceMetadataRequest>?
                evidence = null)
    {
        return new SubmitAssistanceRequestRequest(
            Guid.NewGuid(),
            operationalAreaId,
            "Medical",
            "Urgent medicine is required for affected residents.",
            4,
            evidence ?? []);
    }

    private static AssistanceRequest CreateDomainRequest(
        Guid requesterUserId,
        string referenceNumber = "AST-TEST-001")
    {
        return new AssistanceRequest(
            Guid.NewGuid(),
            requesterUserId,
            referenceNumber,
            "Medical",
            "Urgent medicine is required for affected residents.",
            4);
    }

    private static EvidenceMetadata CreateEvidence(
        Guid requestId,
        Guid uploaderUserId)
    {
        return new EvidenceMetadata(
            requestId,
            "medical-report.pdf",
            "application/pdf",
            2048,
            "evidence/requests/medical-report.pdf",
            uploaderUserId,
            "Medical report supplied by requester.");
    }

    private static AssistanceRequestAccessContext
    OwnerOnlyAccess(Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    private static AssistanceRequestAccessContext
        ReadAllAccess(Guid userId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: true,
            new HashSet<Guid>(),
            new HashSet<Guid>());
    }

    private static AssistanceRequestAccessContext
        CrisisScopedAccess(
            Guid userId,
            Guid crisisId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid> { crisisId },
            new HashSet<Guid>());
    }

    private static AssistanceRequestAccessContext
        OperationalAreaScopedAccess(
            Guid userId,
            Guid operationalAreaId)
    {
        return new AssistanceRequestAccessContext(
            userId,
            CanReadAll: false,
            new HashSet<Guid>(),
            new HashSet<Guid>
            {
            operationalAreaId
            });
    }
    private static AssistanceRequestService CreateService(
    FakeAssistanceRequestRepository repository)
    {
        return new AssistanceRequestService(
            repository,
            NullLogger<AssistanceRequestService>.Instance);
    }
}