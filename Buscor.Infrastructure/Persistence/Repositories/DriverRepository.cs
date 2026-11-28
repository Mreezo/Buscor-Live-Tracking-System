
using Buscor.Application.Abstractions;
using Buscor.Domain.Entities;
using Buscor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Buscor.Infrastructure.Persistence.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly BuscorDbContext _context;

    public DriverRepository(BuscorDbContext context)
    {
        _context = context;
    }

    public async Task<Driver?> GetByEntraIdentityAsync(
        Guid entraTenantId,
        Guid entraObjectId)
    {
        return await _context.Set<Driver>()
            .AsNoTracking()
            .FirstOrDefaultAsync(driver =>
                driver.EntraTenantId == entraTenantId &&
                driver.EntraObjectId == entraObjectId);
    }

    public async Task<Driver?> GetByIdAsync(Guid id)
    {
        return await _context.Drivers
            .FirstOrDefaultAsync(driver => driver.Id == id);

    }

}