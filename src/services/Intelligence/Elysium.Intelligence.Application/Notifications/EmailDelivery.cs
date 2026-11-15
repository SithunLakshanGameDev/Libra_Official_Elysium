using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;

namespace Elysium.Intelligence.Application.Notifications;

public enum EmailSendOutcome
{
    Success = 1,
    Transient = 2,
    Permanent = 3
}

public sealed record RenderedEmail(string Recipient, string Subject, string Body);

public sealed record EmailSendResult(EmailSendOutcome Outcome, string? Reason)
{
    public static EmailSendResult Success()
    {
        return new EmailSendResult(EmailSendOutcome.Success, null);
    }

    public static EmailSendResult Transient(string reason)
    {
        return new EmailSendResult(EmailSendOutcome.Transient, reason);
    }

    public static EmailSendResult Permanent(string reason)
    {
        return new EmailSendResult(EmailSendOutcome.Permanent, reason);
    }
}

public interface IEmailSender
{
    Task<EmailSendResult> SendAsync(RenderedEmail email, CancellationToken cancellationToken);
}

public sealed record EmailSendCommand(
    string IdempotencyKey,
    string Recipient,
    string TemplateKey,
    string SubjectType,
    Guid SubjectId,
    IReadOnlyDictionary<string, string>? Tokens);

public sealed record EmailDeliveryResult(
    Guid AttemptId,
    NotificationDeliveryStatus Status,
    int AttemptCount,
    bool Duplicate,
    bool IsTerminal,
    string? FailureReason);

public sealed class EmailAlreadyStoredException : Exception
{
    public EmailAlreadyStoredException()
        : base("This idempotency key is already stored.")
    {
    }
}

public sealed class EmailConflictException : Exception
{
    public EmailConflictException(string message)
        : base(message)
    {
    }
}

public interface IEmailDeliveryStore
{
    Task<NotificationAttempt?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task AddAsync(NotificationAttempt attempt, CancellationToken cancellationToken);

    void AddAudit(AuditRecord audit);

    Task SaveAsync(CancellationToken cancellationToken);
}
