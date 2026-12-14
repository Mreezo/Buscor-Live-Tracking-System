using Buscor.Application.Abstractions.Persistence;
using Buscor.Domain.Entities;
using Buscor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Buscor.Infrastructure.Repositories;

public class BusRepository : IBusRepository
{
    private readonly BuscorDbContext _context;

    public BusRepository(BuscorDbContext context)
    {
        _context = context;
    }

    public async Task<Bus?> GetByIdAsync(
        Guid busId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Buses
            .FirstOrDefaultAsync(
                bus => bus.Id == busId,
                cancellationToken);
    }
}