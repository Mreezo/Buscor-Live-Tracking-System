
using Buscor.Application.DTOs;
using Buscor.Application.Features.Trips.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Buscor.API.Controllers;

[ApiController]
[Route("api/trips")]
[Authorize]
public class TripsController : ControllerBase
{
    private readonly GetTripService _getTripService;

    public TripsController(GetTripService getTripService)
    {
        _getTripService = getTripService;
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
}