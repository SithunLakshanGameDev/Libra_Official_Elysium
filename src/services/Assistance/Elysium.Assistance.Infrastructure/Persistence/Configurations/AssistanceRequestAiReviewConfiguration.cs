using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AssistanceRequestAiReviewConfiguration
    : IEntityTypeConfiguration<
        AssistanceRequestAiReview>
{
    public void Configure(
        EntityTypeBuilder<
            AssistanceRequestAiReview> builder)
    {
        builder.ToTable(
            "AssistanceRequestAiReviews");

        builder.HasKey(review => review.Id);

        builder.Property(review => review.Id)
            .ValueGeneratedNever();

        builder.Property(review =>
                review.AssistanceRequestId)
            .IsRequired();

        builder.Property(review =>
                review.AiRecommendationSnapshotId)
            .IsRequired();

        builder.Property(review =>
                review.IntelligenceRecommendationId)
            .IsRequired();

        builder.Property(review =>
                review.ReviewSequence)
            .IsRequired();

        builder.Property(review => review.Decision)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(review =>
                review.OverrideReason)
            .HasMaxLength(
                AssistanceRequestAiReview
                    .MaxOverrideReasonLength);

        builder.Property(review => review.ReviewNotes)
            .HasMaxLength(
                AssistanceRequestAiReview
                    .MaxReviewNotesLength);

        builder.Property(review =>
            review.ModifiedPriority);

        builder.Property(review =>
            review.ModifiedCoordinatorUserId);

        builder.Property(review =>
                review.ReviewerUserId)
            .IsRequired();

        builder.Property(review =>
                review.ReviewedAtUtc)
            .IsRequired();

        builder.Property(review =>
                review.CorrelationId)
            .HasMaxLength(
                AssistanceRequestAiReview
                    .MaxCorrelationIdLength)
            .IsRequired();

        builder.Property(review => review.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(review =>
                review.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<
                AssistanceRequestAiRecommendation>()
            .WithMany()
            .HasForeignKey(review =>
                review.AiRecommendationSnapshotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(review => new
        {
            review.AiRecommendationSnapshotId,
            review.ReviewSequence
        })
        .IsUnique();

        builder.HasIndex(review => new
        {
            review.AssistanceRequestId,
            review.ReviewedAtUtc
        });

        builder.HasIndex(review =>
            review.ReviewerUserId);
    }
}