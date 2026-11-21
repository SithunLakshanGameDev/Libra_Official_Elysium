using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class RecommendationRepository : IRecommendationRepository
{
    private readonly IntelligenceDbContext _db;

    public RecommendationRepository(IntelligenceDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(
        Recommendation recommendation,
        AuditRecord audit,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recommendation);
        ArgumentNullException.ThrowIfNull(audit);

        _db.Recommendations.Add(recommendation);
        _db.AuditRecords.Add(audit);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Recommendations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task SaveReviewAsync(
        Recommendation recommendation,
        HumanReview review,
        AuditRecord audit,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recommendation);
        ArgumentNullException.ThrowIfNull(review);
        ArgumentNullException.ThrowIfNull(audit);

        _db.HumanReviews.Add(review);
        _db.AuditRecords.Add(audit);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditRecord>> ListAuditsAsync(
        string subjectType,
        Guid? subjectId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        var query = _db.AuditRecords.AsQueryable()
            .Where(x => x.SubjectType == subjectType);

        if (subjectId is Guid id)
        {
            query = query.Where(x => x.SubjectId == id);
        }

        return await query
            .OrderBy(x => x.OccurredAtUtc)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
