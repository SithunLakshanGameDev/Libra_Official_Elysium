using Elysium.Intelligence.Domain.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Intelligence.Infrastructure.Persistence.Configurations;

internal sealed class HumanReviewConfiguration : IEntityTypeConfiguration<HumanReview>
{
    public void Configure(EntityTypeBuilder<HumanReview> builder)
    {
        builder.ToTable("HumanReviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Decision).HasConversion<int>();
        builder.Property(x => x.OverrideReason).HasMaxLength(2000);

        builder.HasIndex(x => x.RecommendationId);
        builder.HasIndex(x => x.ReviewerUserId);

        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
