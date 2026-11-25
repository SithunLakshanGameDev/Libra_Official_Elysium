using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class
    AssistanceRequestAiRecommendationConfiguration
    : IEntityTypeConfiguration<
        AssistanceRequestAiRecommendation>
{
    public void Configure(
        EntityTypeBuilder<
            AssistanceRequestAiRecommendation> builder)
    {
        builder.ToTable(
            "AssistanceRequestAiRecommendations");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .ValueGeneratedNever();

        builder.Property(item =>
                item.AssistanceRequestId)
            .IsRequired();

        builder.Property(item =>
                item.IntelligenceRecommendationId)
            .IsRequired();

        builder.Property(item =>
                item.IntelligenceRowVersion)
            .IsRequired();

        builder.Property(item => item.SubjectType)
            .HasMaxLength(
                AssistanceRequestAiRecommendation
                    .MaxSubjectTypeLength)
            .IsRequired();

        builder.Property(item =>
                item.RecommendationKind)
            .HasMaxLength(
                AssistanceRequestAiRecommendation
                    .MaxKindLength)
            .IsRequired();

        builder.Property(item => item.ProviderName)
            .HasMaxLength(
                AssistanceRequestAiRecommendation
                    .MaxProviderNameLength)
            .IsRequired();

        builder.Property(item => item.ProviderVersion)
            .HasMaxLength(
                AssistanceRequestAiRecommendation
                    .MaxProviderVersionLength)
            .IsRequired();

        builder.Property(item => item.Confidence)
            .HasPrecision(5, 4)
            .IsRequired();

        builder.Property(item =>
            item.RecommendedPriority);

        builder.Property(item => item.Score)
            .HasPrecision(5, 4);

        builder.Property(item => item.Explanation)
            .HasMaxLength(
                AssistanceRequestAiRecommendation
                    .MaxExplanationLength)
            .IsRequired();

        builder.Property(item => item.GeneratedAtUtc)
            .IsRequired();

        builder.Property(item => item.ReceivedAtUtc)
            .IsRequired();

        builder.Property(item => item.CorrelationId)
            .IsRequired();

        builder.Property(item => item.SourceMessageId)
            .IsRequired();

        builder.HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(item =>
                item.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(item =>
                item.IntelligenceRecommendationId)
            .IsUnique();

        builder.HasIndex(item => new
        {
            item.AssistanceRequestId,
            item.ReceivedAtUtc
        });

        builder.HasIndex(item => item.SourceMessageId)
            .IsUnique();
    }
}