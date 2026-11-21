namespace Elysium.Resources.Api.Auth;

public static class ResourcesAuth
{
    public const string WritePolicy = "ResourcesWrite";

    public static readonly string[] WriteRoles =
    [
        "LogisticsManager",
        "SystemAdministrator"
    ];
}