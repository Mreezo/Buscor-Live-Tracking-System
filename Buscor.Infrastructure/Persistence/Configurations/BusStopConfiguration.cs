
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class BusStopConfiguration
    : IEntityTypeConfiguration<BusStop>
{
    public void Configure(EntityTypeBuilder<BusStop> builder)
    {
        builder.ToTable("BusStops", table =>
        {
            table.HasCheckConstraint(
                "CK_BusStops_Latitude",
                "[Latitude] BETWEEN -90 AND 90");

            table.HasCheckConstraint(
                "CK_BusStops_Longitude",
                "[Longitude] BETWEEN -180 AND 180");
        });

        builder.HasKey(stop => stop.Id);

        builder.Property(stop => stop.StopName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(stop => stop.Latitude)
            .IsRequired()
            .HasPrecision(9, 6);

        builder.Property(stop => stop.Longitude)
            .IsRequired()
            .HasPrecision(9, 6);

        builder.Property(stop => stop.IsActive)
            .IsRequired();
    }
}