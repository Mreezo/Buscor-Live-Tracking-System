using Buscor.Application.DTOs;
using Buscor.Application.Features.Trips.Commands;
using Buscor.Application.Features.Trips.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace Buscor.API.Controllers;

[ApiController]
[Route("api/trips")]
[Authorize]
public class TripsController : ControllerBase
{
    private readonly GetTripService _getTripService;
    private readonly CreateTripService _createTripService;

    public TripsController(
        GetTripService getTripService,
        CreateTripService createTripService)
    {
        _getTripService = getTripService;
        _createTripService = createTripService;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TripDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("A valid trip ID is required.");
        }

        var trip = await _getTripService.ExecuteAsync(
            id,
            cancellationToken);

        if (trip is null)
        {
            return NotFound();
        }

        return Ok(trip);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [RequiredScope("access_as_user")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateTrip(
        [FromBody] CreateTripRequest request)
    {
        try
        {
            var tripId = await _createTripService
                .ExecuteAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = tripId },
                new
                {
                    tripId,
                    message = "Trip created successfully."
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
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