
using Buscor.Application.Abstractions;
using Buscor.Domain.Entities;
using Buscor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Buscor.Infrastructure.Repositories;

public class ScheduleRepository : IScheduleRepository
{
    private readonly BuscorDbContext _context;

    public ScheduleRepository(BuscorDbContext context)
    {
        _context = context;
    }

    public async Task<Schedule?> GetByIdAsync(Guid id)
    {
        return await _context.Schedules
            .FirstOrDefaultAsync(schedule => schedule.Id == id);
    }
}