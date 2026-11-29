using Microsoft.AspNetCore.Authorization;

namespace Elysium.Assistance.Api.Authorization;

internal static class AssistanceClaimTypes
{
    public const string Permission = "permission";
    public const string CrisisScope = "crisis_scope";

    public const string OperationalAreaScope = "operational_area_scope";
}

internal static class AssistancePermissions
{
    public const string Submit = "assistance.requests.submit";

    public const string ReadOwn = "assistance.requests.read-own";

    public const string ReadScoped = "assistance.requests.read-scoped";

    public const string ReadAll = "assistance.requests.read-all";

    public const string Assign = "assistance.requests.assign";

    public const string ChangeStatus = "assistance.requests.change-status";

    public const string Close = "assistance.requests.close";

    public const string Escalate = "assistance.requests.escalate";

    public const string ResolveEscalation = "assistance.requests.resolve-escalation";

    public const string CaptureAiRecommendation = "assistance.requests.ai-recommendation.capture";

    public const string ReviewAiRecommendation = "assistance.requests.ai-review";

    public const string ReadAiReviews = "assistance.requests.ai-review.read";

    public const string ManageIncidents = "incidents.manage";

    public const string PublishAlerts = "alerts.publish";
}

internal static class AssistancePolicies
{
    public const string Submit = "AssistanceRequest.Submit";

    public const string Read = "AssistanceRequest.Read";

    public const string Assign = "AssistanceRequest.Assign";

    public const string ChangeStatus = "AssistanceRequest.ChangeStatus";

    public const string Close = "AssistanceRequest.Close";

    public const string Escalate = "AssistanceRequest.Escalate";

    public const string ResolveEscalation = "AssistanceRequest.ResolveEscalation";

    public const string CaptureAiRecommendation = "AssistanceRequest.CaptureAiRecommendation";

    public const string ReviewAiRecommendation = "AssistanceRequest.ReviewAiRecommendation";

    public const string ReadAiReviews = "AssistanceRequest.ReadAiReviews";

    public const string ManageIncidents = "EmergencyOps.ManageIncidents";

    public const string PublishAlerts = "EmergencyOps.PublishAlerts";
}

internal static class AssistanceAuthorizationExtensions
{
    /// Registers a policy for an authenticated user holding the given
    /// permission, or any one of them when several are supplied.
    public static void AddPermissionPolicy(this AuthorizationOptions options,string policyName,params string[] permissions)
    {
        options.AddPolicy(
            policyName,
            policy =>
            {
                policy.RequireAuthenticatedUser();

                if (permissions.Length == 1)
                {
                    policy.RequireClaim(
                        AssistanceClaimTypes.Permission,
                        permissions[0]);
                    return;
                }

                policy.RequireAssertion(context =>
                    permissions.Any(permission =>
                        context.User.HasClaim(
                            AssistanceClaimTypes.Permission,
                            permission)));
            });
    }
}
