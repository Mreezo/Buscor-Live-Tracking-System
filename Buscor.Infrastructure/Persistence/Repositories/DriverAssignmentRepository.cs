
using Buscor.Application.Abstractions;
using Buscor.Domain.Entities;
using Buscor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Buscor.Infrastructure.Repositories;

public class DriverAssignmentRepository
    : IDriverAssignmentRepository
{
    private readonly BuscorDbContext _context;

    public DriverAssignmentRepository(BuscorDbContext context)
    {
        _context = context;
    }

    public async Task<DriverAssignment?> GetByIdAsync(Guid id)
    {
        return await _context.DriverAssignments
            .FirstOrDefaultAsync(assignment => assignment.Id == id);
    }

    public async Task<IReadOnlyList<DriverAssignment>> GetByDriverIdAsync(
        Guid driverId)
    {
        return await _context.DriverAssignments
            .Where(assignment => assignment.DriverId == driverId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<DriverAssignment>> GetByScheduleIdAsync(
        Guid scheduleId)
    {
        return await _context.DriverAssignments
            .Where(assignment => assignment.ScheduleId == scheduleId)
            .ToListAsync();
    }

    public async Task<bool> ExistsActiveAssignmentAsync(
        Guid driverId, Guid scheduleId)
    {
        return await _context.DriverAssignments
            .AnyAsync(assignment =>
                assignment.DriverId == driverId &&
                assignment.ScheduleId == scheduleId &&
                assignment.IsActive);
    }

    public async Task AddAsync(DriverAssignment assignment)
    {
        await _context.DriverAssignments.AddAsync(assignment);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DriverAssignment assignment)
    {
        _context.DriverAssignments.Update(assignment);

        await _context.SaveChangesAsync();
    }
}