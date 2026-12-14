using Buscor.Application.Abstractions;
using Buscor.Application.Abstractions.Persistence;
using Buscor.Application.DTOs;
using Buscor.Domain.Entities;

namespace Buscor.Application.Features.Trips.Commands;

public class CreateTripService
{
    private readonly ITripRepository _tripRepository;
    private readonly IScheduleRepository _scheduleRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IBusRepository _busRepository;
    private readonly IDriverAssignmentRepository _assignmentRepository;

    public CreateTripService(
        ITripRepository tripRepository,
        IScheduleRepository scheduleRepository,
        IDriverRepository driverRepository,
        IBusRepository busRepository,
        IDriverAssignmentRepository assignmentRepository)
    {
        _tripRepository = tripRepository;
        _scheduleRepository = scheduleRepository;
        _driverRepository = driverRepository;
        _busRepository = busRepository;
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateTripRequest request)
    {
        // Validate schedule ID
        if (request.ScheduleId == Guid.Empty)
            throw new ArgumentException("Schedule ID is required.");

        // Retrieve schedule
        var schedule = await _scheduleRepository
            .GetByIdAsync(request.ScheduleId);

        // Check if schedule exists
        if (schedule is null)
            throw new KeyNotFoundException("Schedule not found.");

        // Check if schedule is active
        if (!schedule.IsActive)
            throw new InvalidOperationException("Schedule is inactive.");

        // Validate trip date
        if (request.TripDate == default)
            throw new ArgumentException("Trip date is required.");

        // Check if trip date matches scheduled day
        if (request.TripDate.DayOfWeek != schedule.DayOfWeek)
            throw new InvalidOperationException(
                "Trip date does not match the scheduled day.");

        // Validate driver ID
        if (request.DriverId == Guid.Empty)
            throw new ArgumentException("Driver ID is required.");

        // Retrieve driver
        var driver = await _driverRepository
            .GetByIdAsync(request.DriverId);

        // Check if driver exists
        if (driver is null)
            throw new KeyNotFoundException("Driver not found.");

        // Check if driver is active
        if (!driver.IsActive)
            throw new InvalidOperationException("Driver is inactive.");

        // Check if the driver is assigned to the schedule
        var isAssigned = await _assignmentRepository
            .ExistsActiveAssignmentAsync(
                request.DriverId,
                request.ScheduleId);

        if (!isAssigned)
            throw new InvalidOperationException(
                "Driver is not assigned to this schedule.");

        // Validate bus ID
        if (request.BusId == Guid.Empty)
            throw new ArgumentException("Bus ID is required.");

        // Retrieve bus
        var bus = await _busRepository
            .GetByIdAsync(request.BusId);

        // Check if bus exists
        if (bus is null)
            throw new KeyNotFoundException("Bus not found.");

        // Check if bus is active
        if (!bus.IsActive)
            throw new InvalidOperationException("Bus is inactive.");

        // Prevent duplicate trips
        var tripExists = await _tripRepository.ExistsAsync(
            request.ScheduleId,
            request.TripDate);

        if (tripExists)
            throw new InvalidOperationException(
                "A trip already exists for this schedule and date.");
        // Create the trip
        var trip = new Trip(
            schedule.Id,
            schedule.RouteId,
            driver.Id,
            bus.Id,
            request.TripDate);

        // Add the trip to the repository
        await _tripRepository.AddAsync(trip);

        // Save the trip to the database
        await _tripRepository.SaveChangesAsync();

        // Return the newly created trip ID
        return trip.Id;
    }
}