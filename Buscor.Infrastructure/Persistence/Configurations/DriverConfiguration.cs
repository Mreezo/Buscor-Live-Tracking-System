
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Buscor.Infrastructure.Persistence.Configurations;

public class DriverConfiguration
    : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Drivers");

        builder.HasKey(driver => driver.Id);

        builder.Property(driver => driver.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(driver => driver.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(driver => driver.EmployeeNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(driver => driver.EmployeeNumber)
            .IsUnique();

        builder.Property(driver => driver.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(driver => driver.IsActive)
            .IsRequired();
    }
}
