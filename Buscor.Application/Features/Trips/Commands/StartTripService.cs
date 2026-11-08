using Buscor.Application.Abstractions.Persistence;

namespace Buscor.Application.Features.Trips.Commands;

public class StartTripService
{
    private readonly ITripRepository _tripRepository;

    public StartTripService(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    public async Task ExecuteAsync(
        Guid tripId,
        CancellationToken cancellationToken = default)
    {
        if (tripId == Guid.Empty)
            throw new ArgumentException(
                "A valid trip ID is required.",
                nameof(tripId));

        var trip = await _tripRepository.GetByIdAsync(
            tripId,
            cancellationToken);

        if (trip is null)
            throw new KeyNotFoundException(
                "The requested trip was not found.");

        trip.StartTrip(DateTimeOffset.UtcNow);

        await _tripRepository.SaveChangesAsync(
            cancellationToken);
    }
}
