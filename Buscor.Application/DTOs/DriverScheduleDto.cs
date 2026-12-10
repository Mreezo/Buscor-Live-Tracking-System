using System;
using System.Collections.Generic;
using System.Text;

namespace Buscor.Application.DTOs;

public class DriverScheduleDto
{
    public Guid AssignmentId { get; set; }

    public Guid ScheduleId { get; set; }

    public Guid RouteId { get; set; }

    public string RouteCode { get; set; } = string.Empty;

    public string RouteName { get; set; } = string.Empty;

    public TimeOnly DepartureTime { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public bool IsActive { get; set; }
}
