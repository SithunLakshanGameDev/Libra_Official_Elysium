namespace Elysium.Assistance.Domain.OperationalAreas;

public sealed class OperationalArea
{
    public const int MinimumRadiusMetres = 50;

    public const int MaximumRadiusMetres = 200_000;

    private OperationalArea()
    {
    }

    public OperationalArea(
        Guid crisisId,
        string title,
        string description,
        OperationalAreaSeverity severity,
        decimal latitude,
        decimal longitude,
        int radiusMetres,
        bool isPublic,
        Guid createdByUserId)
    {
        ValidateGeography(latitude, longitude, radiusMetres);

        if (crisisId == Guid.Empty)
        {
            throw new ArgumentException(
                "Crisis ID is required.",
                nameof(crisisId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Operational area title is required.",
                nameof(title));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Creator user ID is required.",
                nameof(createdByUserId));
        }

        Id = Guid.NewGuid();
        CrisisId = crisisId;
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Severity = severity;
        Latitude = latitude;
        Longitude = longitude;
        RadiusMetres = radiusMetres;
        Status = OperationalAreaStatus.Active;
        IsPublic = isPublic;
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid CrisisId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public OperationalAreaSeverity Severity { get; private set; }

    public OperationalAreaStatus Status { get; private set; }

    public bool IsPublic { get; private set; }

    public decimal Latitude { get; private set; }

    public decimal Longitude { get; private set; }

    public int RadiusMetres { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void Update(
        string title,
        string description,
        OperationalAreaSeverity severity,
        decimal latitude,
        decimal longitude,
        int radiusMetres,
        bool isPublic,
        OperationalAreaStatus status)
    {
        ValidateGeography(latitude, longitude, radiusMetres);

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Operational area title is required.",
                nameof(title));
        }

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Severity = severity;
        Latitude = latitude;
        Longitude = longitude;
        RadiusMetres = radiusMetres;
        IsPublic = isPublic;
        Status = status;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public static void ValidateGeography(
        decimal latitude,
        decimal longitude,
        int radiusMetres)
    {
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

        if (radiusMetres is < MinimumRadiusMetres or > MaximumRadiusMetres)
        {
            throw new ArgumentOutOfRangeException(
                nameof(radiusMetres),
                $"Radius must be between {MinimumRadiusMetres} and {MaximumRadiusMetres} metres.");
        }
    }
}