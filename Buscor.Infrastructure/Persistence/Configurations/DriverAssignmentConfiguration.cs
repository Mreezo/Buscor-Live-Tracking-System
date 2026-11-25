
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class DriverAssignmentConfiguration
    : IEntityTypeConfiguration<DriverAssignment>
{
    public void Configure(
        EntityTypeBuilder<DriverAssignment> builder)
    {
        builder.ToTable("DriverAssignments");

        // Primary key

        builder.HasKey(assignment => assignment.Id);

        // Required driver

        builder.Property(assignment => assignment.DriverId)
            .IsRequired();

        // Required schedule

        builder.Property(assignment => assignment.ScheduleId)
            .IsRequired();

        // Assignment status

        builder.Property(assignment => assignment.IsActive)
            .IsRequired();

        // Prevent duplicate active driver assignments

        builder.HasIndex(assignment => new
        {
            assignment.DriverId,
            assignment.ScheduleId
        })
        .IsUnique()
        .HasFilter("[IsActive] = 1");

        // One Driver can have many assignments

        builder.HasOne<Driver>()
            .WithMany()
            .HasForeignKey(assignment => assignment.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // One Schedule can have many assignments

        builder.HasOne<Schedule>()
            .WithMany()
            .HasForeignKey(assignment => assignment.ScheduleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}