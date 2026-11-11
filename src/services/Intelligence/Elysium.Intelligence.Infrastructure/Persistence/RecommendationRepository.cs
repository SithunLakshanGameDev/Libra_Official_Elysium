using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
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
}
