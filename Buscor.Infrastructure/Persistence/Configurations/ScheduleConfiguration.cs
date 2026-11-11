
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BusRoute = Buscor.Domain.Entities.Route;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class ScheduleConfiguration
    : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.ToTable("Schedules");

        
        // Primary key
        
        builder.HasKey(schedule => schedule.Id);

        // The route this schedule belongs to

        builder.Property(schedule => schedule.RouteId)
            .IsRequired();

        // Recurring departure time

        builder.Property(schedule => schedule.DepartureTime)
            .IsRequired()
            .HasColumnType("time(0)");

        // Day of the week

        builder.Property(schedule => schedule.DayOfWeek)
            .IsRequired()
            .HasConversion<int>();

        // Whether this schedule is currently active

        builder.Property(schedule => schedule.IsActive)
            .IsRequired();

        // Prevent identical schedules for the same route

        builder.HasIndex(schedule => new
        {
            schedule.RouteId,
            schedule.DayOfWeek,
            schedule.DepartureTime
        }).IsUnique();

        // One Route can have many Schedules

        builder.HasOne<BusRoute>()
            .WithMany()
            .HasForeignKey(schedule => schedule.RouteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
