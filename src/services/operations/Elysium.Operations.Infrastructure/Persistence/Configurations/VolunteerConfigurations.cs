using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Operations.Infrastructure.Persistence.Configurations;

public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> b)
    {
        b.ToTable("Skills");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Description).HasMaxLength(500);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => x.Name).IsUnique();
    }
}

public class VolunteerConfiguration : IEntityTypeConfiguration<Volunteer>
{
    public void Configure(EntityTypeBuilder<Volunteer> b)
    {
        b.ToTable("Volunteers");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Email).HasMaxLength(256);
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Area).HasMaxLength(200);
        b.Property(x => x.Experience).HasMaxLength(2000);
        b.Property(x => x.PreferredCategories).HasMaxLength(2000);
        b.Property(x => x.EmergencyContactName).HasMaxLength(200);
        b.Property(x => x.EmergencyContactPhone).HasMaxLength(30);
        b.Property(x => x.AdditionalInfo).HasMaxLength(4000);
        b.Property(x => x.VerificationStatus).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.VerificationNote).HasMaxLength(500);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasIndex(x => x.VerificationStatus);
        b.Metadata.FindNavigation(nameof(Volunteer.Skills))!.SetPropertyAccessMode(PropertyAccessMode.Field);
        b.Metadata.FindNavigation(nameof(Volunteer.Availability))!.SetPropertyAccessMode(PropertyAccessMode.Field);
        b.HasMany(x => x.Skills).WithOne().HasForeignKey(s => s.VolunteerId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Availability).WithOne().HasForeignKey(a => a.VolunteerId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class VolunteerSkillConfiguration : IEntityTypeConfiguration<VolunteerSkill>
{
    public void Configure(EntityTypeBuilder<VolunteerSkill> b)
    {
        b.ToTable("VolunteerSkills");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.VolunteerId, x.SkillId }).IsUnique();
    }
}

public class VolunteerAvailabilityConfiguration : IEntityTypeConfiguration<VolunteerAvailability>
{
    public void Configure(EntityTypeBuilder<VolunteerAvailability> b)
    {
        b.ToTable("VolunteerAvailabilities", t => t.HasCheckConstraint("CK_VolunteerAvailabilities_Range", "[ToUtc] > [FromUtc]"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => new { x.VolunteerId, x.FromUtc });
    }
}

public class VolunteerTaskRequiredSkillConfiguration : IEntityTypeConfiguration<VolunteerTaskRequiredSkill>
{
    public void Configure(EntityTypeBuilder<VolunteerTaskRequiredSkill> b)
    {
        b.ToTable("VolunteerTaskRequiredSkills");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.VolunteerTaskId, x.SkillId }).IsUnique();
    }
}

public class VolunteerTaskConfiguration : IEntityTypeConfiguration<VolunteerTask>
{
    public void Configure(EntityTypeBuilder<VolunteerTask> b)
    {
        b.ToTable("VolunteerTasks", t => t.HasCheckConstraint("CK_VolunteerTasks_Range", "[EndUtc] > [StartUtc]"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.Category).HasMaxLength(100);
        b.Property(x => x.LocationName).HasMaxLength(200);
        b.Property(x => x.ReportingInstructions).HasMaxLength(2000);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.PublishStatus).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Source).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Capacity).HasDefaultValue(1);
        b.Property(x => x.HeldCount).HasDefaultValue(0);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne<Skill>().WithMany().HasForeignKey(x => x.RequiredSkillId).OnDelete(DeleteBehavior.Restrict);
        b.Metadata.FindNavigation(nameof(VolunteerTask.RequiredSkills))!.SetPropertyAccessMode(PropertyAccessMode.Field);
        b.HasMany(x => x.RequiredSkills).WithOne().HasForeignKey(s => s.VolunteerTaskId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.ShelterId);
        b.HasIndex(x => new { x.Status, x.StartUtc });
        b.HasIndex(x => new { x.PublishStatus, x.StartUtc });
        b.HasIndex(x => x.Category);
    }
}

public class TaskAssignmentConfiguration : IEntityTypeConfiguration<TaskAssignment>
{
    public void Configure(EntityTypeBuilder<TaskAssignment> b)
    {
        b.ToTable("TaskAssignments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Reference).HasMaxLength(32).IsRequired();
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.DeclineReason).HasMaxLength(500);
        b.Property(x => x.CancelReason).HasMaxLength(500);
        b.Property(x => x.CompletionNotes).HasMaxLength(1000);
        b.Property(x => x.CompletionEvidenceReference).HasMaxLength(500);
        b.Property(x => x.Feedback).HasMaxLength(1000);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne<VolunteerTask>().WithMany().HasForeignKey(x => x.TaskId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Volunteer>().WithMany().HasForeignKey(x => x.VolunteerId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.Reference).IsUnique();
        b.HasIndex(x => new { x.TaskId, x.VolunteerId })
            .IsUnique()
            .HasFilter("[Status] IN ('PendingConfirmation','Confirmed','InfoRequested')");
        b.HasIndex(x => new { x.VolunteerId, x.Status });
    }
}