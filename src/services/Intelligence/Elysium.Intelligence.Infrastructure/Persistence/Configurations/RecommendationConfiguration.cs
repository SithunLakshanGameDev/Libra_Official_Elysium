using Elysium.Intelligence.Domain.Recommendations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Intelligence.Infrastructure.Persistence.Configurations;

internal sealed class RecommendationConfiguration : IEntityTypeConfiguration<Recommendation>
{
    public void Configure(EntityTypeBuilder<Recommendation> builder)
    {
        builder.ToTable("Recommendations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SubjectType).HasMaxLength(Recommendation.MaxSubjectTypeLength).IsRequired();
        builder.Property(x => x.Kind).HasConversion<int>();
        builder.Property(x => x.ProviderName).HasMaxLength(64).IsRequired();
        builder.Property(x => x.ProviderVersion).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Confidence).HasPrecision(5, 4);
        builder.Property(x => x.Priority).HasConversion<int?>();
        builder.Property(x => x.Score).HasPrecision(5, 4);
        builder.Property(x => x.Explanation).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasIndex(x => new { x.SubjectType, x.SubjectId });
        builder.HasIndex(x => x.Status);

        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
