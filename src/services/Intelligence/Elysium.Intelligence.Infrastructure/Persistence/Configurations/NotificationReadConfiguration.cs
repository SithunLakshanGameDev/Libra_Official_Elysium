using Elysium.Intelligence.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Intelligence.Infrastructure.Persistence.Configurations;

internal sealed class NotificationReadConfiguration : IEntityTypeConfiguration<NotificationRead>
{
    public void Configure(EntityTypeBuilder<NotificationRead> builder)
    {
        builder.ToTable("NotificationReads");

        builder.HasKey(x => new { x.UserId, x.NotificationId });

        builder.Property(x => x.UserId).HasMaxLength(128).IsRequired();

        builder.HasIndex(x => x.NotificationId);
    }
}