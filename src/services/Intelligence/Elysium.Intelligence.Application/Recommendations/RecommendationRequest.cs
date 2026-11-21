using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed record RecommendationRequest(
    Guid SubjectId,
    string SubjectType,
    RecommendationKind Kind,
    int? Urgency,
    int? PeopleAffected,
    decimal? CoverageRatio);
