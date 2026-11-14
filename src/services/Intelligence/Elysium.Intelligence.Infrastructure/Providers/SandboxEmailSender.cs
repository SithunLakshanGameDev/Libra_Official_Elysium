using System.Collections.Concurrent;
using Elysium.Intelligence.Application.Notifications;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class SandboxEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, int> _attempts = new(StringComparer.OrdinalIgnoreCase);

    public async Task<EmailSendResult> SendAsync(RenderedEmail email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);
        cancellationToken.ThrowIfCancellationRequested();

        var recipient = email.Recipient.Trim();
        var count = _attempts.AddOrUpdate(recipient, 1, (_, current) => current + 1);

        if (recipient.StartsWith("permanent@", StringComparison.OrdinalIgnoreCase))
        {
            return EmailSendResult.Permanent("The mailbox rejected the message.");
        }

        if (recipient.StartsWith("transient@", StringComparison.OrdinalIgnoreCase))
        {
            return EmailSendResult.Transient("The mailbox is temporarily unavailable.");
        }

        if (recipient.StartsWith("flaky@", StringComparison.OrdinalIgnoreCase) && count == 1)
        {
            return EmailSendResult.Transient("The mailbox is temporarily unavailable.");
        }

        if (recipient.StartsWith("slow@", StringComparison.OrdinalIgnoreCase))
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }

        return EmailSendResult.Success();
    }
}
