namespace Elysium.Assistance.Api.Authorization;

internal static class AssistanceClaimTypes
{
    public const string Permission = "permission";
    public const string CrisisScope = "crisis_scope";

    public const string OperationalAreaScope =
        "operational_area_scope";
}

internal static class AssistancePermissions
{
    public const string Submit =
        "assistance.requests.submit";

    public const string ReadOwn =
        "assistance.requests.read-own";

    public const string ReadScoped =
        "assistance.requests.read-scoped";

    public const string ReadAll =
        "assistance.requests.read-all";
}

internal static class AssistancePolicies
{
    public const string Submit =
        "AssistanceRequest.Submit";

    public const string Read =
        "AssistanceRequest.Read";
}