
using Buscor.Application.Abstractions;
using Buscor.Domain.Entities;

namespace Buscor.Application.Features.Drivers.Queries;

public class GetAuthenticatedDriverService
{
    private readonly IDriverRepository _driverRepository;

    public GetAuthenticatedDriverService(
        IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<Driver?> ExecuteAsync(
        Guid entraTenantId,
        Guid entraObjectId)
    {
        var driver = await _driverRepository
            .GetByEntraIdentityAsync(
                entraTenantId,
                entraObjectId);

        if (driver is null || !driver.IsActive)
        {
            return null;
        }

        return driver;
    }
}