using Elysium.Assistance.Application.EmergencyOps;

namespace Elysium.Assistance.Tests.Application.EmergencyOps;

public sealed class EmergencyOpsPermissionRulesTests
{
    [Theory]
    [InlineData("EmergencyCoordinator")]
    [InlineData("SystemAdministrator")]
    public void EmergencyRoles_CanManageIncidentsAndZones(string role)
    {
        Assert.True(
            EmergencyOpsPermissionRules.CanManageIncidentsAndZones([role]));
        Assert.True(
            EmergencyOpsPermissionRules.CanPublishOrEditAlerts([role]));
    }

    [Fact]
    public void CaseManager_CannotManageIncidentsOrPublishAlerts()
    {
        Assert.True(
            EmergencyOpsPermissionRules.CaseManagerCannotManageEmergencyOps(
                ["CaseManager"]));
        Assert.False(
            EmergencyOpsPermissionRules.CanManageIncidentsAndZones(
                ["CaseManager"]));
        Assert.False(
            EmergencyOpsPermissionRules.CanPublishOrEditAlerts(
                ["CaseManager"]));
    }
}