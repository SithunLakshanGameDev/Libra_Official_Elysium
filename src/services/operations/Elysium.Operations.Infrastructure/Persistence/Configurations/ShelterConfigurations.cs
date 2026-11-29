using Elysium.Operations.Domain.Shelters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Operations.Infrastructure.Persistence.Configurations;

public class ShelterConfiguration : IEntityTypeConfiguration<Shelter>
{
    public void Configure(EntityTypeBuilder<Shelter> b)
    {
        b.ToTable("Shelters", t =>
        {
            t.HasCheckConstraint("CK_Shelters_Capacity_NonNegative", "[Capacity] >= 0");
            t.HasCheckConstraint("CK_Shelters_Occupancy_WithinCapacity", "[Occupancy] >= 0 AND [Occupancy] <= [Capacity]");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Address).HasMaxLength(500);
        b.Property(x => x.Type).HasMaxLength(50);
        b.Property(x => x.ContactPhone).HasMaxLength(30);
        b.Property(x => x.ContactEmail).HasMaxLength(256);
        b.Property(x => x.AccessibilityNotes).HasMaxLength(2000);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.RowVersion).IsRowVersion(); // concurrency token for capacity/occupancy
        b.HasIndex(x => x.Name);
        b.HasIndex(x => x.CrisisEventId);
        b.Metadata.FindNavigation(nameof(Shelter.Facilities))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
        b.HasMany(x => x.Facilities).WithOne().HasForeignKey(f => f.ShelterId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ShelterFacilityConfiguration : IEntityTypeConfiguration<ShelterFacility>
{
    public void Configure(EntityTypeBuilder<ShelterFacility> b)
    {
        b.ToTable("ShelterFacilities");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.Property(x => x.RowVersion).IsRowVersion();
    }
}

public class ShelterChangeLogConfiguration : IEntityTypeConfiguration<ShelterChangeLog>
{
    public void Configure(EntityTypeBuilder<ShelterChangeLog> b)
    {
        b.ToTable("ShelterChangeLogs");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.ChangeType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Details).HasMaxLength(1000).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne<Shelter>().WithMany().HasForeignKey(x => x.ShelterId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ShelterId, x.CreatedAtUtc });
    }
}

public class ShelterAllocationConfiguration : IEntityTypeConfiguration<ShelterAllocation>
{
    public void Configure(EntityTypeBuilder<ShelterAllocation> b)
    {
        b.ToTable("ShelterAllocations", t => t.HasCheckConstraint("CK_ShelterAllocations_People_Positive", "[People] > 0"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne<Shelter>().WithMany().HasForeignKey(x => x.ShelterId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ShelterId, x.Status });
        // one active allocation per assistance request (guards duplicate/racing allocations at DB level)
        b.HasIndex(x => x.AssistanceRequestId).IsUnique()
            .HasFilter("[AssistanceRequestId] IS NOT NULL AND [Status] = 'Active'");
    }
}

public class ShelterAdministratorAssignmentConfiguration : IEntityTypeConfiguration<ShelterAdministratorAssignment>
{
    public void Configure(EntityTypeBuilder<ShelterAdministratorAssignment> b)
    {
        b.ToTable("ShelterAdministratorAssignments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne<Shelter>().WithMany().HasForeignKey(x => x.ShelterId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.ShelterId);
        b.HasIndex(x => x.UserId);
        b.HasIndex(x => new { x.ShelterId, x.UserId }).IsUnique()
            .HasFilter("[RemovedAtUtc] IS NULL");
    }
}
