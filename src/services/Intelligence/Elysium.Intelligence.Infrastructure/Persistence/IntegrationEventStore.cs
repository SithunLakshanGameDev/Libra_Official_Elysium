using Elysium.Intelligence.Application.Integration;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Integration;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class IntegrationEventStore : IIntegrationEventStore
{
    private readonly IntelligenceDbContext _db;

    public IntegrationEventStore(IntelligenceDbContext db)
    {
        _db = db;
    }

    public async Task ExecuteAsync(Func<Task> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (!_db.Database.IsRelational())
        {
            await work();
            return;
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        await work();
        await transaction.CommitAsync(cancellationToken);
    }

    public Task<bool> HasInboxAsync(Guid messageId, string consumerName, CancellationToken cancellationToken)
    {
        return _db.InboxMessages.AnyAsync(
            x => x.MessageId == messageId && x.ConsumerName == consumerName,
            cancellationToken);
    }

    public Task<Recommendation?> GetRecommendationAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Recommendations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddRecommendationAsync(
        Recommendation recommendation,
        AuditRecord audit,
        InboxMessage inbox,
        Func<Recommendation, OutboxMessage> createOutbox,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recommendation);
        ArgumentNullException.ThrowIfNull(audit);
        ArgumentNullException.ThrowIfNull(inbox);
        ArgumentNullException.ThrowIfNull(createOutbox);

        _db.Recommendations.Add(recommendation);
        _db.AuditRecords.Add(audit);
        _db.InboxMessages.Add(inbox);
        await _db.SaveChangesAsync(cancellationToken);

        _db.OutboxMessages.Add(createOutbox(recommendation));
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddReviewAsync(
        HumanReview review,
        AuditRecord audit,
        InboxMessage inbox,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(review);
        ArgumentNullException.ThrowIfNull(audit);
        ArgumentNullException.ThrowIfNull(inbox);

        _db.HumanReviews.Add(review);
        _db.AuditRecords.Add(audit);
        _db.InboxMessages.Add(inbox);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAuditAndInboxAsync(
        AuditRecord audit,
        InboxMessage inbox,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(audit);
        ArgumentNullException.ThrowIfNull(inbox);

        _db.AuditRecords.Add(audit);
        _db.InboxMessages.Add(inbox);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddInboxAsync(InboxMessage inbox, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inbox);
        _db.InboxMessages.Add(inbox);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OutboxMessage>> ListPendingAsync(CancellationToken cancellationToken)
    {
        return await _db.OutboxMessages
            .Where(x => x.PublishedAtUtc == null && x.DeadLetteredAtUtc == null)
            .OrderBy(x => x.OccurredAtUtc)
            .Take(20)
            .ToListAsync(cancellationToken);
    }

    public Task SaveAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public void Abandon()
    {
        _db.ChangeTracker.Clear();
    }
}
