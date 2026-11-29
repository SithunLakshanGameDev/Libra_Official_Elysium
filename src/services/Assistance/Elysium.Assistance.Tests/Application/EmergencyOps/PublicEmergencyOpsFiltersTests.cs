using Elysium.Assistance.Application.EmergencyOps;
using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Domain.OperationalAreas;

namespace Elysium.Assistance.Tests.Application.EmergencyOps;

public sealed class PublicEmergencyOpsFiltersTests
{
    [Fact]
    public void PublicAffectedArea_HidesPrivateAndInactiveZones()
    {
        var publicActive = CreateArea(isPublic: true, status: OperationalAreaStatus.Active);
        var privateActive = CreateArea(isPublic: false, status: OperationalAreaStatus.Active);
        var publicInactive = CreateArea(isPublic: true, status: OperationalAreaStatus.Inactive);

        Assert.True(PublicEmergencyOpsFilters.IsPubliclyVisible(publicActive));
        Assert.False(PublicEmergencyOpsFilters.IsPubliclyVisible(privateActive));
        Assert.False(PublicEmergencyOpsFilters.IsPubliclyVisible(publicInactive));
    }

    [Fact]
    public void PublicAlerts_HideDraftsAndExpired()
    {
        var utcNow = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        var draft = CreateAlert(AlertStatus.Draft, publishedAt: null, expiresAt: null);
        var published = CreateAlert(
            AlertStatus.Published,
            publishedAt: utcNow.AddHours(-1),
            expiresAt: utcNow.AddHours(1));
        var expired = CreateAlert(
            AlertStatus.Published,
            publishedAt: utcNow.AddDays(-2),
            expiresAt: utcNow.AddHours(-1));

        Assert.False(PublicEmergencyOpsFilters.IsPubliclyVisible(draft, utcNow));
        Assert.True(PublicEmergencyOpsFilters.IsPubliclyVisible(published, utcNow));
        Assert.False(PublicEmergencyOpsFilters.IsPubliclyVisible(expired, utcNow));
    }

    private static OperationalArea CreateArea(
        bool isPublic,
        OperationalAreaStatus status)
    {
        var area = new OperationalArea(
            Guid.NewGuid(),
            "Zone",
            "Description",
            OperationalAreaSeverity.High,
            1.23m,
            103.45m,
            500,
            isPublic,
            Guid.NewGuid());

        if (status != OperationalAreaStatus.Active)
        {
            area.Update(
                area.Title,
                area.Description,
                area.Severity,
                area.Latitude,
                area.Longitude,
                area.RadiusMetres,
                area.IsPublic,
                status);
        }

        return area;
    }

    private static Alert CreateAlert(
        AlertStatus status,
        DateTime? publishedAt,
        DateTime? expiresAt)
    {
        var alert = new Alert(
            null,
            "Title",
            "Body with sufficient content.",
            AlertCategory.EmergencyAlert,
            AlertSeverity.High,
            [],
            null,
            null,
            expiresAt,
            Guid.NewGuid());

        if (status == AlertStatus.Published)
        {
            alert.Publish(publishedAt ?? DateTime.UtcNow);
        }

        return alert;
    }
}