namespace Elysium.Assistance.Domain.OperationalAreas;

public sealed class OperationalArea
{
    private OperationalArea()
    {
    }

    public OperationalArea(
        Guid crisisId,
        string name,
        string description,
        decimal latitude,
        decimal longitude,
        decimal radiusKm)
    {
        if (crisisId == Guid.Empty)
        {
            throw new ArgumentException(
                "Crisis ID is required.",
                nameof(crisisId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Operational area name is required.",
                nameof(name));
        }

        if (latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(
                nameof(latitude),
                "Latitude must be between -90 and 90.");
        }

        if (longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(
                nameof(longitude),
                "Longitude must be between -180 and 180.");
        }

        if (radiusKm <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(radiusKm),
                "Radius must be greater than zero.");
        }

        Id = Guid.NewGuid();
        CrisisId = crisisId;
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Latitude = latitude;
        Longitude = longitude;
        RadiusKm = radiusKm;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid CrisisId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Latitude { get; private set; }

    public decimal Longitude { get; private set; }

    public decimal RadiusKm { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}