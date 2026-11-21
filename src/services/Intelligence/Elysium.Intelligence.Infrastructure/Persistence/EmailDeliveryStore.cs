using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class EmailDeliveryStore : IEmailDeliveryStore
{
    private readonly IntelligenceDbContext _db;

    public EmailDeliveryStore(IntelligenceDbContext db)
    {
        _db = db;
    }

    public Task<NotificationAttempt?> FindByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var key = idempotencyKey.Trim();
        return _db.NotificationAttempts
            .FirstOrDefaultAsync(x => x.IdempotencyKey == key, cancellationToken);
    }

    public async Task AddAsync(NotificationAttempt attempt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attempt);
        _db.NotificationAttempts.Add(attempt);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            _db.Entry(attempt).State = EntityState.Detached;
            throw new EmailAlreadyStoredException();
        }
    }

    public void AddAudit(AuditRecord audit)
    {
        ArgumentNullException.ThrowIfNull(audit);
        _db.AuditRecords.Add(audit);
    }

    public Task SaveAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
