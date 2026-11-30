using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Integration;
using Elysium.Intelligence.Domain.Notifications;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class IntelligenceDbContext : DbContext
{
    public IntelligenceDbContext(DbContextOptions<IntelligenceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    public DbSet<HumanReview> HumanReviews => Set<HumanReview>();

    public DbSet<NotificationAttempt> NotificationAttempts => Set<NotificationAttempt>();

    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();

    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    public DbSet<NotificationRead> NotificationReads => Set<NotificationRead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IntelligenceDbContext).Assembly);
    }

    public override int SaveChanges()
    {
        RejectMutationOfAppendOnlyRecords();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        RejectMutationOfAppendOnlyRecords();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void RejectMutationOfAppendOnlyRecords()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            if (entry.Entity is AuditRecord or HumanReview)
            {
                throw new InvalidOperationException(
                    "Audit records and human reviews are append-only and cannot be changed or deleted.");
            }
        }
    }
}
