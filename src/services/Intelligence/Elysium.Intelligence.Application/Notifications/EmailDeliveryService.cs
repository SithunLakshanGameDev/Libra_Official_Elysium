using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;

namespace Elysium.Intelligence.Application.Notifications;

public sealed class EmailDeliveryOptions
{
    public const string SectionName = "Notifications";

    public int MaxAttempts { get; set; } = 3;

    public int TimeoutMilliseconds { get; set; } = 2000;
}

public sealed class EmailDeliveryService
{
    private readonly IEmailSender _sender;
    private readonly IEmailDeliveryStore _store;
    private readonly EmailDeliveryOptions _options;

    public EmailDeliveryService(
        IEmailSender sender,
        IEmailDeliveryStore store,
        EmailDeliveryOptions options)
    {
        _sender = sender;
        _store = store;
        _options = options;
    }

    public async Task<EmailDeliveryResult> SendAsync(
        EmailSendCommand command,
        Guid actorId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        Validate(command, actorId);

        var existing = await _store.FindByIdempotencyKeyAsync(command.IdempotencyKey, cancellationToken);
        if (existing is not null)
        {
            if (!existing.IsSameRequest(
                    command.Recipient,
                    command.TemplateKey,
                    command.SubjectType,
                    command.SubjectId))
            {
                throw new EmailConflictException(
                    "This idempotency key was already used for a different email.");
            }

            return ToResult(existing, duplicate: true);
        }

        var attempt = new NotificationAttempt(
            NotificationChannel.Email,
            command.Recipient,
            NotificationDeliveryStatus.Pending,
            "sandbox",
            attemptCount: 1,
            command.SubjectType,
            command.SubjectId,
            payloadSummary: $"template={command.TemplateKey}",
            idempotencyKey: command.IdempotencyKey,
            templateKey: command.TemplateKey);

        try
        {
            await _store.AddAsync(attempt, cancellationToken);
        }
        catch (EmailAlreadyStoredException)
        {
            var raced = await _store.FindByIdempotencyKeyAsync(command.IdempotencyKey, cancellationToken);
            if (raced is null)
            {
                throw;
            }

            if (!raced.IsSameRequest(
                    command.Recipient,
                    command.TemplateKey,
                    command.SubjectType,
                    command.SubjectId))
            {
                throw new EmailConflictException(
                    "This idempotency key was already used for a different email.");
            }

            return ToResult(raced, duplicate: true);
        }

        var email = EmailTemplates.Render(command.TemplateKey, command.Recipient, command.Tokens);
        var maxAttempts = Math.Clamp(_options.MaxAttempts, 1, 5);
        var timeout = TimeSpan.FromMilliseconds(Math.Clamp(_options.TimeoutMilliseconds, 200, 10000));
        string? failure = null;

        for (var attemptNumber = 1; attemptNumber <= maxAttempts; attemptNumber++)
        {
            EmailSendResult result;
            try
            {
                using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutSource.CancelAfter(timeout);
                result = await _sender.SendAsync(email, timeoutSource.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                result = EmailSendResult.Transient("The email provider timed out.");
            }

            if (result.Outcome == EmailSendOutcome.Success)
            {
                attempt.RecordDelivery(NotificationDeliveryStatus.Sent, attemptNumber, null, isTerminal: true);
                await _store.SaveAsync(cancellationToken);
                await WriteAudit(attempt, actorId, correlationId, "sent", cancellationToken);
                return ToResult(attempt, duplicate: false);
            }

            failure = string.IsNullOrWhiteSpace(result.Reason)
                ? "The email provider did not accept the message."
                : result.Reason;

            if (result.Outcome == EmailSendOutcome.Permanent || attemptNumber == maxAttempts)
            {
                attempt.RecordDelivery(NotificationDeliveryStatus.Failed, attemptNumber, failure, isTerminal: true);
                await _store.SaveAsync(cancellationToken);
                await WriteAudit(attempt, actorId, correlationId, "failed", cancellationToken);
                return ToResult(attempt, duplicate: false);
            }
        }

        attempt.RecordDelivery(NotificationDeliveryStatus.Failed, maxAttempts, failure, isTerminal: true);
        await _store.SaveAsync(cancellationToken);
        return ToResult(attempt, duplicate: false);
    }

    private async Task WriteAudit(
        NotificationAttempt attempt,
        Guid actorId,
        string? correlationId,
        string outcome,
        CancellationToken cancellationToken)
    {
        _store.AddAudit(new AuditRecord(
            actorId,
            "notification.email",
            attempt.SubjectType,
            attempt.SubjectId,
            $"attemptId={attempt.Id};template={attempt.TemplateKey};status={outcome};attempts={attempt.AttemptCount}",
            correlationId));
        await _store.SaveAsync(cancellationToken);
    }

    private static void Validate(EmailSendCommand command, Guid actorId)
    {
        if (actorId == Guid.Empty)
        {
            throw new ArgumentException("Actor ID is required.", nameof(actorId));
        }

        if (string.IsNullOrWhiteSpace(command.IdempotencyKey))
        {
            throw new ArgumentException("Idempotency key is required.", nameof(command));
        }

        if (command.IdempotencyKey.Trim().Length > 128)
        {
            throw new ArgumentException("Idempotency key must be 128 characters or fewer.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.Recipient) || !command.Recipient.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("A valid recipient is required.", nameof(command));
        }

        if (!EmailTemplates.IsKnown(command.TemplateKey))
        {
            throw new ArgumentException("Email template is not supported.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.SubjectType))
        {
            throw new ArgumentException("Subject type is required.", nameof(command));
        }

        if (command.SubjectId == Guid.Empty)
        {
            throw new ArgumentException("Subject ID is required.", nameof(command));
        }
    }

    private static EmailDeliveryResult ToResult(NotificationAttempt attempt, bool duplicate)
    {
        return new EmailDeliveryResult(
            attempt.Id,
            attempt.Status,
            attempt.AttemptCount,
            duplicate,
            attempt.IsTerminal,
            attempt.FailureReason);
    }
}
