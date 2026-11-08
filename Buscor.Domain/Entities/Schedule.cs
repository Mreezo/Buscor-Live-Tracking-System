using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class Schedule
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid RouteId { get; private set; }

    public TimeOnly DepartureTime { get; private set; }

    public DayOfWeek DayOfWeek { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Schedule()
    {
    }

    public Schedule(
        Guid routeId,
        TimeOnly departureTime,
        DayOfWeek dayOfWeek)
    {
        if (routeId == Guid.Empty)
            throw new ArgumentException(
                "A valid route is required.",
                nameof(routeId));

        if (!Enum.IsDefined(dayOfWeek))
            throw new ArgumentOutOfRangeException(
                nameof(dayOfWeek),
                "A valid day of the week is required.");

        RouteId = routeId;
        DepartureTime = departureTime;
        DayOfWeek = dayOfWeek;
    }

    public void UpdateDepartureTime(TimeOnly newTime)
    {
        DepartureTime = newTime;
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

