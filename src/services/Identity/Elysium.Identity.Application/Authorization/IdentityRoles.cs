namespace Elysium.Identity.Application.Authorization;

public static class IdentityRoles
{
    public const string Citizen = "Citizen";
    public const string EmergencyCoordinator = "EmergencyCoordinator";
    public const string CaseManager = "CaseManager";
    public const string LogisticsManager = "LogisticsManager";
    public const string ShelterAdministrator = "ShelterAdministrator";
    public const string VolunteerCoordinator = "VolunteerCoordinator";
    public const string PartnerOfficer = "PartnerOfficer";
    public const string SystemAdministrator = "SystemAdministrator";

    public static IReadOnlyList<string> All { get; } =
        Array.AsReadOnly(new[]
        {
            Citizen,
            EmergencyCoordinator,
            CaseManager,
            LogisticsManager,
            ShelterAdministrator,
            VolunteerCoordinator,
            PartnerOfficer,
            SystemAdministrator
        });
}
