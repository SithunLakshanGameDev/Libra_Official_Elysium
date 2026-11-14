namespace Elysium.Intelligence.Domain.Notifications;

public sealed class NotificationAttempt
{
    private NotificationAttempt()
    {
    }

    public NotificationAttempt(
        NotificationChannel channel,
        string recipient,
        NotificationDeliveryStatus status,
        string providerName,
        int attemptCount,
        string subjectType,
        Guid subjectId,
        string? payloadSummary = null,
        string? idempotencyKey = null,
        string? templateKey = null)
    {
        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel), "Notification channel is not supported.");
        }

        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw new ArgumentException("Recipient is required.", nameof(recipient));
        }

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), "Notification status is not supported.");
        }

        if (string.IsNullOrWhiteSpace(providerName))
        {
            throw new ArgumentException("Provider name is required.", nameof(providerName));
        }

        if (attemptCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(attemptCount),
                "Attempt count must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(subjectType))
        {
            throw new ArgumentException("Subject type is required.", nameof(subjectType));
        }

        if (subjectId == Guid.Empty)
        {
            throw new ArgumentException("Subject ID is required.", nameof(subjectId));
        }

        Id = Guid.NewGuid();
        Channel = channel;
        Recipient = recipient.Trim();
        Status = status;
        ProviderName = providerName.Trim();
        AttemptCount = attemptCount;
        SubjectType = subjectType.Trim();
        SubjectId = subjectId;
        PayloadSummary = string.IsNullOrWhiteSpace(payloadSummary) ? null : payloadSummary.Trim();
        IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
        TemplateKey = string.IsNullOrWhiteSpace(templateKey) ? null : templateKey.Trim();
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void RecordDelivery(
        NotificationDeliveryStatus status,
        int attemptCount,
        string? failureReason,
        bool isTerminal)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), "Notification status is not supported.");
        }

        if (attemptCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(attemptCount), "Attempt count must be at least 1.");
        }

        Status = status;
        AttemptCount = attemptCount;
        FailureReason = string.IsNullOrWhiteSpace(failureReason) ? null : failureReason.Trim();
        IsTerminal = isTerminal;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public bool IsSameRequest(string recipient, string templateKey, string subjectType, Guid subjectId)
    {
        return string.Equals(Recipient, recipient.Trim(), StringComparison.OrdinalIgnoreCase)
            && string.Equals(TemplateKey, templateKey.Trim(), StringComparison.Ordinal)
            && string.Equals(SubjectType, subjectType.Trim(), StringComparison.Ordinal)
            && SubjectId == subjectId;
    }

    public Guid Id { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public string Recipient { get; private set; } = string.Empty;

    public NotificationDeliveryStatus Status { get; private set; }

    public string ProviderName { get; private set; } = string.Empty;

    public int AttemptCount { get; private set; }

    public string SubjectType { get; private set; } = string.Empty;

    public Guid SubjectId { get; private set; }

    public string? PayloadSummary { get; private set; }

    public string? IdempotencyKey { get; private set; }

    public string? TemplateKey { get; private set; }

    public string? FailureReason { get; private set; }

    public bool IsTerminal { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}
