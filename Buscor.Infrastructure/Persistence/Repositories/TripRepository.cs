
using Buscor.Application.Abstractions.Persistence;
using Buscor.Domain.Entities;
using Buscor.Domain.Enums;
using Buscor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Buscor.Infrastructure.Persistence.Repositories;

public class TripRepository : ITripRepository
{
    private readonly BuscorDbContext _context;

    public TripRepository(BuscorDbContext context)
    {
        _context = context;
    }

    public async Task<Trip?> GetByIdAsync(
        Guid tripId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Trips
            .FirstOrDefaultAsync(
                trip => trip.Id == tripId,
                cancellationToken);
    }

    public async Task AddAsync(
   Trip trip,
   CancellationToken cancellationToken = default)
    {
        await _context.Trips.AddAsync(
            trip,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }


    public async Task<bool> ExistsAsync(
    Guid scheduleId,
    DateOnly tripDate,
    CancellationToken cancellationToken = default)
    {
        return await _context.Trips.AnyAsync(
            trip => trip.ScheduleId == scheduleId
                && trip.TripDate == tripDate
                && trip.Status != TripStatus.Cancelled,
            cancellationToken);
    }
}
