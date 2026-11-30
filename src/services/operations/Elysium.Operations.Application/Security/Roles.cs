namespace Elysium.Operations.Application.Security;

public static class Roles
{
    public const string SystemAdministrator = "SystemAdministrator";
    public const string ShelterAdministrator = "ShelterAdministrator";
    public const string EmergencyCoordinator = "EmergencyCoordinator";
    public const string VolunteerCoordinator = "VolunteerCoordinator";

    public static readonly string[] ShelterManagers = [ShelterAdministrator, SystemAdministrator];
    public static readonly string[] ShelterCatalogManagers = [EmergencyCoordinator, SystemAdministrator];
    public static readonly string[] ShelterOperationalRoles = [ShelterAdministrator, SystemAdministrator];
    public static readonly string[] ShelterAdministratorManagers = [EmergencyCoordinator, SystemAdministrator];
    public static readonly string[] ShelterReviewers = [ShelterAdministrator, SystemAdministrator, EmergencyCoordinator];
    public static readonly string[] VolunteerManagers = [VolunteerCoordinator, SystemAdministrator];
}
