using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public interface IRecommendationRepository
{
    Task AddAsync(
        Recommendation recommendation,
        AuditRecord audit,
        CancellationToken cancellationToken);

    Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken);
}
