
namespace Buscor.Domain.Entities;

public class DriverAssignment
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid DriverId { get; private set; }

    public Guid ScheduleId { get; private set; }

    public bool IsActive { get; private set; } = true;

    private DriverAssignment()
    {
    }

    public DriverAssignment(
        Guid driverId,
        Guid scheduleId)
    {
        if (driverId == Guid.Empty)
            throw new ArgumentException(
                "A valid driver is required.",
                nameof(driverId));

        if (scheduleId == Guid.Empty)
            throw new ArgumentException(
                "A valid schedule is required.",
                nameof(scheduleId));

        DriverId = driverId;
        ScheduleId = scheduleId;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}