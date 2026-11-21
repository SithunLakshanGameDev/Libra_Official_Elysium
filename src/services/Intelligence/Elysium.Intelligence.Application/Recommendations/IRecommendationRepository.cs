using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Application.Recommendations;

public interface IRecommendationRepository
{
    Task AddAsync(
        Recommendation recommendation,
        AuditRecord audit,
        CancellationToken cancellationToken);

    Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task SaveReviewAsync(
        Recommendation recommendation,
        HumanReview review,
        AuditRecord audit,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditRecord>> ListAuditsAsync(
        string subjectType,
        Guid? subjectId,
        int skip,
        int take,
        CancellationToken cancellationToken);
}
