using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Integration;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Application.Integration;

public interface IIntegrationEventStore
{
    Task ExecuteAsync(Func<Task> work, CancellationToken cancellationToken);

    Task<bool> HasInboxAsync(Guid messageId, string consumerName, CancellationToken cancellationToken);

    Task<Recommendation?> GetRecommendationAsync(Guid id, CancellationToken cancellationToken);

    Task AddRecommendationAsync(
        Recommendation recommendation,
        AuditRecord audit,
        InboxMessage inbox,
        Func<Recommendation, OutboxMessage> createOutbox,
        CancellationToken cancellationToken);

    Task AddReviewAsync(
        HumanReview review,
        AuditRecord audit,
        InboxMessage inbox,
        CancellationToken cancellationToken);

    Task AddAuditAndInboxAsync(AuditRecord audit, InboxMessage inbox, CancellationToken cancellationToken);

    Task AddInboxAsync(InboxMessage inbox, CancellationToken cancellationToken);

    Task<IReadOnlyList<OutboxMessage>> ListPendingAsync(CancellationToken cancellationToken);

    Task SaveAsync(CancellationToken cancellationToken);

    void Abandon();
}
