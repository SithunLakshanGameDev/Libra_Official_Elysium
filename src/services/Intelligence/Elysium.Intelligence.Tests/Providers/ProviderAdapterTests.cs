using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Infrastructure.Providers;

namespace Elysium.Intelligence.Tests.Providers;

public sealed class ProviderAdapterTests
{
    [Fact]
    public async Task LocalNotificationProvider_RecordsASentAttempt()
    {
        var provider = new LocalNotificationProvider();
        var subjectId = Guid.NewGuid();

        var attempt = await provider.SendAsync(
            new NotificationMessage(
                NotificationChannel.InApp,
                "case-manager",
                "AssistanceRequest",
                subjectId,
                "Review the priority recommendation."),
            CancellationToken.None);

        Assert.Equal("local", attempt.ProviderName);
        Assert.Equal(NotificationDeliveryStatus.Sent, attempt.Status);
        Assert.Equal(1, attempt.AttemptCount);
        Assert.Equal(subjectId, attempt.SubjectId);
    }

    [Fact]
    public void OpenStreetMapMappingProvider_NormalizesValidCoordinates()
    {
        var provider = new OpenStreetMapMappingProvider();

        var result = provider.Lookup(6.9270794m, 79.8612431m);

        Assert.True(result.Located);
        Assert.Equal(6.927079m, result.Latitude);
        Assert.Equal(79.861243m, result.Longitude);
        Assert.Equal("openstreetmap", result.ProviderName);
    }

    [Fact]
    public void OpenStreetMapMappingProvider_RejectsCoordinatesOutsideWgs84()
    {
        var provider = new OpenStreetMapMappingProvider();

        var result = provider.Lookup(91m, 0m);

        Assert.False(result.Located);
        Assert.Null(result.Latitude);
        Assert.Equal("Coordinates are outside the WGS84 range.", result.FailureReason);
    }

    [Fact]
    public async Task AdvisoryRecommendationService_RecordsAnAuditEntryForTheSubject()
    {
        var repository = new RecordingRecommendationRepository();
        var service = new AdvisoryRecommendationService(
            new FallbackAiRecommendationProvider(
                new ExternalAiProviderAdapter(),
                new RuleBasedRecommendationProvider()),
            repository);
        var subjectId = Guid.NewGuid();
        var actorId = Guid.NewGuid();

        var advisory = await service.CreateAsync(
            new RecommendationRequest(
                subjectId,
                "AssistanceRequest",
                RecommendationKind.Priority,
                50,
                250,
                0.5m),
            actorId,
            CancellationToken.None);

        Assert.Equal(subjectId, advisory.Audit.SubjectId);
        Assert.Equal(actorId, advisory.Audit.ActorId);
        Assert.Equal("recommendation.recorded", advisory.Audit.Action);
        Assert.Contains("provider=rule-based", advisory.Audit.PayloadSummary, StringComparison.Ordinal);
        Assert.Contains("version=2", advisory.Audit.PayloadSummary, StringComparison.Ordinal);
        Assert.Contains("priority=Medium", advisory.Audit.PayloadSummary, StringComparison.Ordinal);
        Assert.Contains("requiresReview=True", advisory.Audit.PayloadSummary, StringComparison.Ordinal);
        Assert.Same(advisory.Recommendation, repository.Recommendation);
        Assert.Same(advisory.Audit, repository.Audit);
    }

    private sealed class RecordingRecommendationRepository : IRecommendationRepository
    {
        public Recommendation? Recommendation { get; private set; }

        public AuditRecord? Audit { get; private set; }

        public Task AddAsync(
            Recommendation recommendation,
            AuditRecord audit,
            CancellationToken cancellationToken)
        {
            Recommendation = recommendation;
            Audit = audit;
            return Task.CompletedTask;
        }

        public Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken)
        {
            if (Recommendation is not null && Recommendation.Id == id)
            {
                return Task.FromResult<Recommendation?>(Recommendation);
            }

            return Task.FromResult<Recommendation?>(null);
        }

        public Task SaveReviewAsync(
            Recommendation recommendation,
            Elysium.Intelligence.Domain.Reviews.HumanReview review,
            AuditRecord audit,
            CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<AuditRecord>> ListAuditsAsync(
            string subjectType,
            Guid? subjectId,
            int skip,
            int take,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<AuditRecord> records = Audit is null ? [] : [Audit];
            return Task.FromResult(records);
        }
    }
}
