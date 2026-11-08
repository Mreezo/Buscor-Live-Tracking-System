using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class RouteStop
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid RouteId { get; private set; }

    public Guid BusStopId { get; private set; }

    public int StopOrder { get; private set; }

    private RouteStop()
    {
    }

    public RouteStop(
        Guid routeId,
        Guid busStopId,
        int stopOrder)
    {
        if (routeId == Guid.Empty)
            throw new ArgumentException(
                "A valid route is required.",
                nameof(routeId));

        if (busStopId == Guid.Empty)
            throw new ArgumentException(
                "A valid bus stop is required.",
                nameof(busStopId));

        if (stopOrder <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(stopOrder),
                "Stop order must be greater than zero.");

        RouteId = routeId;
        BusStopId = busStopId;
        StopOrder = stopOrder;
    }

    public void UpdateStopOrder(int newStopOrder)
    {
        if (newStopOrder <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(newStopOrder),
                "Stop order must be greater than zero.");

        StopOrder = newStopOrder;
    }
}

