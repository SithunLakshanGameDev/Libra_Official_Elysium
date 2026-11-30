using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Domain.OperationalAreas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AssistanceRequestConfiguration
    : IEntityTypeConfiguration<AssistanceRequest>
{
    public void Configure(
        EntityTypeBuilder<AssistanceRequest> builder)
    {
        builder.ToTable("AssistanceRequests");

        builder.HasKey(request => request.Id);

        builder.Property(request => request.Id)
            .ValueGeneratedNever();

        builder.Property(request => request.ReferenceNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(request => request.CrisisId)
            .IsRequired();

        builder.Property(request => request.OperationalAreaId);

        builder.Property(request => request.RequesterUserId);

        builder.Property(request => request.GuestContactName)
            .HasMaxLength(200);

        builder.Property(request => request.GuestContactPhone)
            .HasMaxLength(50);

        builder.Property(request => request.GuestContactEmail)
            .HasMaxLength(256);

        builder.Property(request => request.TrackingCodeHash)
            .HasMaxLength(128);

        builder.Property(request => request.Urgency)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(request => request.RequestType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(request => request.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(request => request.PeopleAffected)
            .IsRequired();

        builder.Property(request => request.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(
                request => request.AssignedCoordinatorUserId);

        builder.Property(request => request.ClosedByUserId);

        builder.Property(request => request.ClosedAtUtc);

        builder.Property(request => request.ClosureReason)
            .HasMaxLength(1000);

        builder.Property(request => request.SubmittedAtUtc)
            .IsRequired();

        builder.Property(request => request.UpdatedAtUtc)
            .IsRequired();

        builder.Property(request => request.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne<Crisis>()
            .WithMany()
            .HasForeignKey(request => request.CrisisId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<OperationalArea>()
            .WithMany()
            .HasForeignKey(request => request.OperationalAreaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(request => request.ReferenceNumber)
            .IsUnique();

        builder.HasIndex(request => request.CrisisId);

        builder.HasIndex(request => request.OperationalAreaId);

        builder.HasIndex(request => request.RequesterUserId);

        builder.HasIndex(
            request => request.AssignedCoordinatorUserId);

        builder.HasIndex(request => request.Status);

        builder.HasIndex(request => request.SubmittedAtUtc);

        builder.HasIndex(request => new
        {
            request.Status,
            request.SubmittedAtUtc
        });

        builder.HasIndex(request => request.ClosedByUserId);

        builder.HasIndex(request => request.ClosedAtUtc);
    }
}