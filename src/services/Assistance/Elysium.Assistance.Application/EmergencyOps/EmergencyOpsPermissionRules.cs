namespace Elysium.Assistance.Application.EmergencyOps;

public static class EmergencyOpsPermissionRules
{
    private const string EmergencyCoordinator = "EmergencyCoordinator";
    private const string SystemAdministrator = "SystemAdministrator";
    private const string CaseManager = "CaseManager";

    public static bool CanManageIncidentsAndZones(
        IEnumerable<string> roles)
    {
        var set = roles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return set.Contains(EmergencyCoordinator)
            || set.Contains(SystemAdministrator);
    }

    public static bool CanPublishOrEditAlerts(
        IEnumerable<string> roles)
    {
        return CanManageIncidentsAndZones(roles);
    }

    public static bool CaseManagerCannotManageEmergencyOps(
        IEnumerable<string> roles)
    {
        var set = roles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return set.Contains(CaseManager)
            && !CanManageIncidentsAndZones(roles);
    }
}