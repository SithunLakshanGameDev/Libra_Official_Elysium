namespace Elysium.Assistance.Domain.Crises;

public sealed class Crisis
{
    private Crisis()
    {
    }

    public Crisis(
        string name,
        string description,
        DateTime startedAtUtc,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Crisis name is required.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Crisis description is required.",
                nameof(description));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Creator user ID is required.",
                nameof(createdByUserId));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description.Trim();
        Status = CrisisStatus.Draft;
        StartedAtUtc = EnsureUtc(startedAtUtc);
        CreatedAtUtc = DateTime.UtcNow;
        CreatedByUserId = createdByUserId;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public CrisisStatus Status { get; private set; }

    public DateTime StartedAtUtc { get; private set; }

    public DateTime? EndedAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    private static DateTime EnsureUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Utc
            ? value
            : value.ToUniversalTime();
    }
}