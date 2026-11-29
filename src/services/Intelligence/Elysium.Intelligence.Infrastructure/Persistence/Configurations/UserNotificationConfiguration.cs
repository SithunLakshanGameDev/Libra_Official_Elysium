using Elysium.Intelligence.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Intelligence.Infrastructure.Persistence.Configurations;

internal sealed class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        builder.ToTable("UserNotifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecipientUserId).HasMaxLength(128);
        builder.Property(x => x.RecipientRole).HasMaxLength(64);
        builder.Property(x => x.Type).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Body).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.Link).HasMaxLength(512);
        builder.Property(x => x.SourceMessageId).HasMaxLength(128).IsRequired();

        builder.HasIndex(x => x.SourceMessageId).IsUnique();
        builder.HasIndex(x => x.RecipientUserId);
        builder.HasIndex(x => x.RecipientRole);
        builder.HasIndex(x => x.CreatedAtUtc);
    }
}