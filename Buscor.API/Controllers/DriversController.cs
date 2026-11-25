
using Buscor.Application.Features.Drivers.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.Resource;

namespace Buscor.API.Controllers;

[ApiController]
[Route("api/drivers")]
[Authorize]
[RequiredScope("access_as_user")]
public class DriversController : ControllerBase
{
    private readonly GetAuthenticatedDriverService _driverService;

    public DriversController(
        GetAuthenticatedDriverService driverService)
    {
        _driverService = driverService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var tenantId = User.GetTenantId();
        var objectId = User.GetObjectId();

        if (!Guid.TryParse(tenantId, out var entraTenantId) ||
            !Guid.TryParse(objectId, out var entraObjectId))
        {
            return Forbid();
        }

        var driver = await _driverService.ExecuteAsync(
            entraTenantId,
            entraObjectId);

        if (driver is null)
        {
            return Forbid();
        }

        return Ok(new
        {
            driver.Id,
            driver.FirstName,
            driver.LastName,
            driver.EmployeeNumber,
            driver.IsActive
        });
    }
}