
using Buscor.Application.Abstractions.Persistence;
using Buscor.Application.DTOs;

namespace Buscor.Application.Features.Trips.Queries;

public class GetTripService
{
    private readonly ITripRepository _tripRepository;

    public GetTripService(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public async Task<TripDto?> ExecuteAsync(
        Guid tripId,
        CancellationToken cancellationToken = default)
    {
        if (tripId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid trip ID is required.",
                nameof(tripId));
        }

        var trip = await _tripRepository.GetByIdAsync(
            tripId,
            cancellationToken);

        if (trip is null)
        {
            return null;
        }

        return new TripDto
        {
            Id = trip.Id,
            ScheduleId = trip.ScheduleId,
            RouteId = trip.RouteId,
            DriverId = trip.DriverId,
            BusId = trip.BusId,
            TripDate = trip.TripDate,
            Status = trip.Status,
            ActualStartTime = trip.ActualStartTime,
            ActualEndTime = trip.ActualEndTime
        };
    }
}
