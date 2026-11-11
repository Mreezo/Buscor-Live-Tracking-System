
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BusRoute = Buscor.Domain.Entities.Route;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class RouteConfiguration
    : IEntityTypeConfiguration<BusRoute>
{
    public void Configure(EntityTypeBuilder<BusRoute> builder) 
    {
        builder.ToTable("Routes", table =>
        {
            table.HasCheckConstraint(
                "CK_Routes_DistanceKm",
                "[DistanceKm] > 0");
        });

        builder.HasKey(route => route.Id);

        builder.Property(route => route.RouteCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(route => route.RouteCode)
            .IsUnique();

        builder.Property(route => route.RouteName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(route => route.StartingLocation)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(route => route.Destination)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(route => route.DistanceKm)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(route => route.IsActive)
            .IsRequired();
    }
}
