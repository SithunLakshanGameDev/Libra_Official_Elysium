using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence.Outbox;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Persistence;

public class IdentityDbContext
    : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext<ApplicationUser>
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(user =>
        {
            user.Property(x => x.Id).HasMaxLength(128);

            user.Property(x => x.FullName)
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.Entity<IdentityRole>()
            .Property(x => x.Id)
            .HasMaxLength(128);

        builder.Entity<IdentityUserLogin<string>>(login =>
        {
            login.Property(x => x.LoginProvider).HasMaxLength(128);
            login.Property(x => x.ProviderKey).HasMaxLength(128);
        });

        builder.Entity<IdentityUserToken<string>>(token =>
        {
            token.Property(x => x.LoginProvider).HasMaxLength(128);
            token.Property(x => x.Name).HasMaxLength(128);
        });

        builder.Entity<OutboxMessage>(message =>
        {
            message.ToTable("OutboxMessages");

            message.HasKey(x => x.MessageId);

            message.Property(x => x.EventType)
                .HasMaxLength(200)
                .IsRequired();

            message.Property(x => x.Producer)
                .HasMaxLength(100)
                .IsRequired();

            message.Property(x => x.Payload)
                .IsRequired();

            message.HasIndex(x => new
            {
                x.PublishedAtUtc,
                x.OccurredAtUtc
            });
        });

                builder.Entity<RefreshToken>(token =>
        {
            token.ToTable("RefreshTokens");

            token.HasKey(x => x.Id);

            token.Property(x => x.UserId)
                .HasMaxLength(128)
                .IsRequired();

            token.Property(x => x.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            token.HasIndex(x => x.TokenHash)
                .IsUnique();

            token.Property(x => x.SecurityStamp)
                .HasMaxLength(256)
                .IsRequired();

            token.Property(x => x.RowVersion)
                .IsRowVersion();

            token.HasIndex(x => x.FamilyId);

            token.HasIndex(x => new
            {
                x.UserId,
                x.ExpiresAtUtc
            });

            token.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}