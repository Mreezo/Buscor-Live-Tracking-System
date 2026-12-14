namespace Buscor.Application.DTOs;

public class CreateTripRequest
{
    public Guid ScheduleId { get; set; }

    public Guid DriverId { get; set; }

    public Guid BusId { get; set; }

    public DateOnly TripDate { get; set; }
}