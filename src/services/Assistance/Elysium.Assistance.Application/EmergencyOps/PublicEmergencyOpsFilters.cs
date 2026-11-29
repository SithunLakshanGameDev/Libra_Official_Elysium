using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Domain.OperationalAreas;

namespace Elysium.Assistance.Application.EmergencyOps;

public static class PublicEmergencyOpsFilters
{
    public static bool IsPubliclyVisible(OperationalArea area)
    {
        ArgumentNullException.ThrowIfNull(area);

        return area.Status == OperationalAreaStatus.Active
            && area.IsPublic;
    }

    public static bool IsPubliclyVisible(Alert alert, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(alert);

        if (alert.Status != AlertStatus.Published)
        {
            return false;
        }

        return !alert.ExpiresAtUtc.HasValue
            || alert.ExpiresAtUtc.Value > utcNow;
    }
}