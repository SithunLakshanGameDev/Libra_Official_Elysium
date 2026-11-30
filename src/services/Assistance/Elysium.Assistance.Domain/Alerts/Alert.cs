using System.Text.Json;

namespace Elysium.Assistance.Domain.Alerts;

public sealed class Alert
{
    private Alert()
    {
    }

    public Alert(
        Guid? crisisId,
        string title,
        string body,
        AlertCategory category,
        AlertSeverity severity,
        IReadOnlyCollection<Guid> affectedAreaIds,
        string? locationText,
        string? issuingAuthority,
        DateTime? expiresAtUtc,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Alert title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Alert body is required.", nameof(body));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Creator user ID is required.",
                nameof(createdByUserId));
        }

        if (expiresAtUtc.HasValue)
        {
            expiresAtUtc = EnsureUtc(expiresAtUtc.Value);
        }

        Id = Guid.NewGuid();
        CrisisId = crisisId;
        Title = title.Trim();
        Body = body.Trim();
        Category = category;
        Severity = severity;
        AffectedAreaIdsJson = SerializeAreaIds(affectedAreaIds);
        LocationText = locationText?.Trim();
        IssuingAuthority = issuingAuthority?.Trim();
        ExpiresAtUtc = expiresAtUtc;
        Status = AlertStatus.Draft;
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid? CrisisId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public AlertCategory Category { get; private set; }

    public AlertSeverity Severity { get; private set; }

    public string AffectedAreaIdsJson { get; private set; } = "[]";

    public string? LocationText { get; private set; }

    public string? IssuingAuthority { get; private set; }

    public DateTime? PublishedAtUtc { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    public AlertStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public IReadOnlyCollection<Guid> GetAffectedAreaIds()
    {
        return JsonSerializer.Deserialize<List<Guid>>(AffectedAreaIdsJson)
            ?? [];
    }

    public void UpdateDraft(
        Guid? crisisId,
        string title,
        string body,
        AlertCategory category,
        AlertSeverity severity,
        IReadOnlyCollection<Guid> affectedAreaIds,
        string? locationText,
        string? issuingAuthority,
        DateTime? expiresAtUtc)
    {
        if (Status is AlertStatus.Archived)
        {
            throw new InvalidOperationException(
                "Archived alerts cannot be edited.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Alert title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Alert body is required.", nameof(body));
        }

        CrisisId = crisisId;
        Title = title.Trim();
        Body = body.Trim();
        Category = category;
        Severity = severity;
        AffectedAreaIdsJson = SerializeAreaIds(affectedAreaIds);
        LocationText = locationText?.Trim();
        IssuingAuthority = issuingAuthority?.Trim();
        ExpiresAtUtc = expiresAtUtc.HasValue
            ? EnsureUtc(expiresAtUtc.Value)
            : null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Publish(DateTime publishedAtUtc)
    {
        if (Status is AlertStatus.Archived)
        {
            throw new InvalidOperationException(
                "Archived alerts cannot be published.");
        }

        Status = AlertStatus.Published;
        PublishedAtUtc = EnsureUtc(publishedAtUtc);
        UpdatedAtUtc = PublishedAtUtc.Value;
    }

    public void Archive()
    {
        Status = AlertStatus.Archived;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public string CreateSnapshotJson()
    {
        return JsonSerializer.Serialize(new AlertSnapshot(
            Id,
            CrisisId,
            Title,
            Body,
            Category.ToString(),
            Severity.ToString(),
            AffectedAreaIdsJson,
            LocationText,
            IssuingAuthority,
            PublishedAtUtc,
            ExpiresAtUtc,
            Status.ToString()));
    }

    private static string SerializeAreaIds(IReadOnlyCollection<Guid> affectedAreaIds)
    {
        var ids = affectedAreaIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        return JsonSerializer.Serialize(ids);
    }

    private static DateTime EnsureUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
    }

    private sealed record AlertSnapshot(
        Guid Id,
        Guid? CrisisId,
        string Title,
        string Body,
        string Category,
        string Severity,
        string AffectedAreaIdsJson,
        string? LocationText,
        string? IssuingAuthority,
        DateTime? PublishedAtUtc,
        DateTime? ExpiresAtUtc,
        string Status);
}