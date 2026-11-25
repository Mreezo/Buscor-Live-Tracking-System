
using Buscor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BusRoute = Buscor.Domain.Entities.Route;

namespace Buscor.Infrastructure.Persistence;

public class BuscorDbContext : DbContext
{
    public BuscorDbContext(
        DbContextOptions<BuscorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Bus> Buses => Set<Bus>();

    public DbSet<Driver> Drivers => Set<Driver>();

    public DbSet<BusRoute> Routes => Set<BusRoute>();

    public DbSet<BusStop> BusStops => Set<BusStop>();

    public DbSet<RouteStop> RouteStops => Set<RouteStop>();

    public DbSet<Schedule> Schedules => Set<Schedule>();

    public DbSet<Trip> Trips => Set<Trip>();

    public DbSet<DriverAssignment> DriverAssignments
    => Set<DriverAssignment>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BuscorDbContext).Assembly);
    }
}
