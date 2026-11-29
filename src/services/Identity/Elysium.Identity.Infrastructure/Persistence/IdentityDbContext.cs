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

    public DbSet<Elysium.Identity.Domain.Organisations.Organisation> Organisations =>
        Set<Elysium.Identity.Domain.Organisations.Organisation>();
    public DbSet<Elysium.Identity.Domain.Organisations.Membership> Memberships =>
        Set<Elysium.Identity.Domain.Organisations.Membership>();
    public DbSet<StaffInvitation> StaffInvitations => Set<StaffInvitation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Elysium.Identity.Domain.Organisations.Organisation>(org =>
        {
            org.ToTable("Organisations");
            org.HasKey(x => x.Id);
            org.Property(x => x.Name).HasMaxLength(200).IsRequired();
            org.Property(x => x.NormalizedName).HasMaxLength(200).IsRequired();
            org.HasIndex(x => x.NormalizedName).IsUnique();
            org.Property(x => x.Version).IsConcurrencyToken();
            org.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            org.Property(x => x.RequestedByUserId).HasMaxLength(128);
            org.Property(x => x.ContactEmail).HasMaxLength(256);
            org.Property(x => x.Description).HasMaxLength(2000);
            org.Property(x => x.ReviewReason).HasMaxLength(500);
            org.Property(x => x.ReviewedByUserId).HasMaxLength(128);
            org.HasIndex(x => x.Status);
        });
        builder.Entity<Elysium.Identity.Domain.Organisations.Membership>(member =>
        {
            member.ToTable("Memberships");
            member.HasKey(x => new { x.OrganisationId, x.UserId });
            member.Property(x => x.UserId).HasMaxLength(128);
            member.Property(x => x.Role).HasMaxLength(30).IsRequired();
            member.HasOne(x => x.Organisation).WithMany()
                .HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Cascade);
            member.HasOne<ApplicationUser>().WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<StaffInvitation>(invite =>
        {
            invite.ToTable("StaffInvitations");
            invite.HasKey(x => x.Id);
            invite.Property(x => x.Email).HasMaxLength(256).IsRequired();
            invite.Property(x => x.NormalizedEmail).HasMaxLength(256).IsRequired();
            invite.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            invite.Property(x => x.RoleName).HasMaxLength(64).IsRequired();
            invite.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            invite.Property(x => x.InvitedByUserId).HasMaxLength(128).IsRequired();
            invite.Property(x => x.CreatedUserId).HasMaxLength(128);
            invite.HasIndex(x => x.TokenHash).IsUnique();
            invite.HasIndex(x => x.NormalizedEmail);
        });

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