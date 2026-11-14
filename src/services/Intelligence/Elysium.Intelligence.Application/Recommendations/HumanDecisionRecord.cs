using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed record HumanDecisionRecord(
    Recommendation Recommendation,
    HumanReview Review,
    AuditRecord Audit,
    RecommendationStatus OriginalStatus);
