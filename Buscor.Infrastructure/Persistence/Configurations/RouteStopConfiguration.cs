
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BusRoute = Buscor.Domain.Entities.Route;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class RouteStopConfiguration
    : IEntityTypeConfiguration<RouteStop>
{
    public void Configure(EntityTypeBuilder<RouteStop> builder)
    {
        builder.ToTable("RouteStops", table =>
        {
            table.HasCheckConstraint(
                "CK_RouteStops_StopOrder",
                "[StopOrder] > 0");
        });

        builder.HasKey(rs => rs.Id);

        builder.Property(rs => rs.RouteId)
            .IsRequired();

        builder.Property(rs => rs.BusStopId)
            .IsRequired();

        builder.Property(rs => rs.StopOrder)
            .IsRequired();

        /////////////////////////////////////////////////////
        // A route cannot contain duplicate stop positions.//
        /////////////////////////////////////////////////////
        
        builder.HasIndex(rs => new
        {
            rs.RouteId,
            rs.StopOrder
        }).IsUnique();

        ////////////////////////////////////////////////////////
        // A bus stop cannot be added twice to the same route.//
        ////////////////////////////////////////////////////////
        
        builder.HasIndex(rs => new
        {
            rs.RouteId,
            rs.BusStopId
        }).IsUnique();

        /////////////////////////////////////////
        // Many RouteStops belong to one Route.//
        /////////////////////////////////////////
        
        builder.HasOne<BusRoute>()
            .WithMany()
            .HasForeignKey(rs => rs.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        ///////////////////////////////////////////
        // Many RouteStops reference one BusStop.//
        ///////////////////////////////////////////
        
        builder.HasOne<BusStop>()
            .WithMany()
            .HasForeignKey(rs => rs.BusStopId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}