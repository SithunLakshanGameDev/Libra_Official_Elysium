using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed record AdvisoryRecommendation(Recommendation Recommendation, AuditRecord Audit);
