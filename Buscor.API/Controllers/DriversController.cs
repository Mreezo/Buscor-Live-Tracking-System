
using Buscor.Application.Features.Drivers.Queries;
using Buscor.Application.Features.DriverAssignments.Queries;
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
    private readonly GetDriverSchedulesService _getDriverSchedulesService;

    public DriversController(
     GetAuthenticatedDriverService driverService,
     GetDriverSchedulesService getDriverSchedulesService)
    {
        _driverService = driverService;
        _getDriverSchedulesService = getDriverSchedulesService;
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


    [HttpGet("me/schedules")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> GetMySchedules()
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

        if (driver is null || !driver.IsActive)
        {
            return Forbid();
        }

        var schedules = await _getDriverSchedulesService
            .ExecuteAsync(driver.Id);

        return Ok(schedules);
    }
}