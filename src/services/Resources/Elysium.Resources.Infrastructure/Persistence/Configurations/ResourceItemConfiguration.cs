using Elysium.Resources.Domain.ResourceItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class ResourceItemConfiguration : IEntityTypeConfiguration<ResourceItem>
{
    public void Configure(EntityTypeBuilder<ResourceItem> builder)
    {
        builder.ToTable("ResourceItems");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Unit).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();

        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken()
            .HasMaxLength(8)
            .IsRequired();
    }
}
