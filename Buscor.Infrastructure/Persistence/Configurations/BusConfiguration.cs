
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class BusConfiguration : IEntityTypeConfiguration<Bus>
{
    public void Configure(EntityTypeBuilder<Bus> builder)
    {
        builder.ToTable("Buses", table =>
        {
            table.HasCheckConstraint(
                "CK_Buses_PassengerCapacity",
                "[PassengerCapacity] > 0");
        });

        builder.HasKey(bus => bus.Id);

        builder.Property(bus => bus.FleetNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(bus => bus.FleetNumber)
            .IsUnique();

        builder.Property(bus => bus.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(bus => bus.RegistrationNumber)
            .IsUnique();

        builder.Property(bus => bus.PassengerCapacity)
            .IsRequired();

        builder.Property(bus => bus.IsActive)
            .IsRequired();
    }
}

