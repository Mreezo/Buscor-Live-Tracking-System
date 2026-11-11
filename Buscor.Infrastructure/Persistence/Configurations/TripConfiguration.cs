
using Buscor.Domain.Entities;
using Buscor.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BusRoute = Buscor.Domain.Entities.Route;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class TripConfiguration
    : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips", table =>
        {
            table.HasCheckConstraint(
                "CK_Trips_ActualEndTime",
                "[ActualEndTime] IS NULL OR " +
                "([ActualStartTime] IS NOT NULL AND " +
                "[ActualEndTime] >= [ActualStartTime])");
        });

        // Primary key
        builder.HasKey(trip => trip.Id);

        // Trip date
        builder.Property(trip => trip.TripDate)
            .IsRequired()
            .HasColumnType("date");

        // Trip status
        builder.Property(trip => trip.Status)
            .IsRequired()
            .HasConversion<int>();

        // Actual departure and arrival times
        builder.Property(trip => trip.ActualStartTime)
            .HasColumnType("datetimeoffset");

        builder.Property(trip => trip.ActualEndTime)
            .HasColumnType("datetimeoffset");

        // Schedule relationship
        builder.HasOne<Schedule>()
            .WithMany()
            .HasForeignKey(trip => trip.ScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Route relationship
        builder.HasOne<BusRoute>()
            .WithMany()
            .HasForeignKey(trip => trip.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Driver relationship
        builder.HasOne<Driver>()
            .WithMany()
            .HasForeignKey(trip => trip.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bus relationship
        builder.HasOne<Bus>()
            .WithMany()
            .HasForeignKey(trip => trip.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Find trips by date and route efficiently
        builder.HasIndex(trip => new
        {
            trip.TripDate,
            trip.RouteId
        });

        // Find a driver's trips by date
        builder.HasIndex(trip => new
        {
            trip.DriverId,
            trip.TripDate
        });

        // Find a bus's trips by date
        builder.HasIndex(trip => new
        {
            trip.BusId,
            trip.TripDate
        });
    }
}
