using Buscor.Application.DTOs;
using Buscor.Application.Features.DriverAssignments.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace Buscor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[RequiredScope("access_as_user")]
public class DriverAssignmentsController : ControllerBase
{
    private readonly AssignDriverService _assignDriverService;

    public DriverAssignmentsController(
        AssignDriverService assignDriverService)
    {
        _assignDriverService = assignDriverService;
    }

    [HttpPost]
    public async Task<IActionResult> AssignDriver(
        [FromBody] AssignDriverRequest request)
    {
        if (request.DriverId == Guid.Empty ||
            request.ScheduleId == Guid.Empty)
        {
            return BadRequest("DriverId and ScheduleId are required.");
        }

        try
        {
            var assignmentId = await _assignDriverService
                .ExecuteAsync(request.DriverId, request.ScheduleId);

            return StatusCode(201, new
            {
                AssignmentId = assignmentId,
                Message = "Driver assigned successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}