using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class Route
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string RouteCode { get; private set; } = string.Empty;

    public string RouteName { get; private set; } = string.Empty;

    public string StartingLocation { get; private set; } = string.Empty;

    public string Destination { get; private set; } = string.Empty;

    public decimal DistanceKm { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Route()
    {
    }

    public Route(
        string routeCode,
        string routeName,
        string startingLocation,
        string destination,
        decimal distanceKm)
    {
        if (string.IsNullOrWhiteSpace(routeCode))
            throw new ArgumentException("Route code is required.");

        if (string.IsNullOrWhiteSpace(routeName))
            throw new ArgumentException("Route name is required.");

        if (string.IsNullOrWhiteSpace(startingLocation))
            throw new ArgumentException("Starting location is required.");

        if (string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Destination is required.");

        if (distanceKm <= 0)
            throw new ArgumentException("Route distance must be greater than zero.");

        RouteCode = routeCode.Trim();
        RouteName = routeName.Trim();
        StartingLocation = startingLocation.Trim();
        Destination = destination.Trim();
        DistanceKm = distanceKm;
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
