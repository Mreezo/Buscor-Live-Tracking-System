using Buscor.Domain.Enums;

namespace Buscor.Domain.Entities;

public class Trip
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid ScheduleId { get; private set; }

    public Guid RouteId { get; private set; }

    public Guid DriverId { get; private set; }

    public Guid BusId { get; private set; }

    public DateOnly TripDate { get; private set; }

    public TripStatus Status { get; private set; }
        = TripStatus.Scheduled;

    public DateTimeOffset? ActualStartTime { get; private set; }

    public DateTimeOffset? ActualEndTime { get; private set; }

    private Trip()
    {
    }

    public Trip(
        Guid scheduleId,
        Guid routeId,
        Guid driverId,
        Guid busId,
        DateOnly tripDate)
    {
        if (scheduleId == Guid.Empty)
            throw new ArgumentException(
                "A valid schedule is required.",
                nameof(scheduleId));

        if (routeId == Guid.Empty)
            throw new ArgumentException(
                "A valid route is required.",
                nameof(routeId));

        if (driverId == Guid.Empty)
            throw new ArgumentException(
                "A valid driver is required.",
                nameof(driverId));

        if (busId == Guid.Empty)
            throw new ArgumentException(
                "A valid bus is required.",
                nameof(busId));

        TripDate = tripDate;
        ScheduleId = scheduleId;
        RouteId = routeId;
        DriverId = driverId;
        BusId = busId;
    }

    public void StartTrip(DateTimeOffset startTime)
    {
        if (Status != TripStatus.Scheduled)
            throw new InvalidOperationException(
                "Only scheduled trips can be started.");

        Status = TripStatus.InProgress;
        ActualStartTime = startTime;
    }

    public void CompleteTrip(DateTimeOffset endTime)
    {
        if (Status != TripStatus.InProgress)
            throw new InvalidOperationException(
                "Only trips in progress can be completed.");

        if (endTime < ActualStartTime)
            throw new ArgumentException(
                "End time cannot be before start time.");

        Status = TripStatus.Completed;
        ActualEndTime = endTime;
    }

    public void CancelTrip()
    {
        if (Status != TripStatus.Scheduled)
            throw new InvalidOperationException(
                "Only scheduled trips can be cancelled.");

        Status = TripStatus.Cancelled;
    }
}
