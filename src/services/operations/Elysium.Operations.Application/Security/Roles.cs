namespace Elysium.Operations.Application.Security;

public static class Roles
{
    public const string SystemAdministrator = "SystemAdministrator";
    public const string ShelterAdministrator = "ShelterAdministrator";
    public const string EmergencyCoordinator = "EmergencyCoordinator";
    public const string VolunteerCoordinator = "VolunteerCoordinator";
    public const string Volunteer = "Volunteer";

    public static readonly string[] ShelterManagers = [ShelterAdministrator, SystemAdministrator];
    public static readonly string[] ShelterReviewers = [ShelterAdministrator, SystemAdministrator, EmergencyCoordinator];
    public static readonly string[] VolunteerManagers = [VolunteerCoordinator, SystemAdministrator];
}
