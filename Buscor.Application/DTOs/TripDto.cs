
using Buscor.Domain.Enums;

namespace Buscor.Application.DTOs;

public class TripDto
{
    public Guid Id { get; set; }

    public Guid ScheduleId { get; set; }

    public Guid RouteId { get; set; }

    public Guid DriverId { get; set; }

    public Guid BusId { get; set; }

    public DateOnly TripDate { get; set; }

    public TripStatus Status { get; set; }

    public DateTimeOffset? ActualStartTime { get; set; }

    public DateTimeOffset? ActualEndTime { get; set; }
}