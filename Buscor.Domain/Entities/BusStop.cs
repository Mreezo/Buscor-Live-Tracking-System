using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class BusStop
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string StopName { get; private set; } = string.Empty;

    public decimal Latitude { get; private set; }

    public decimal Longitude { get; private set; }

    public bool IsActive { get; private set; } = true;

    private BusStop()
    {
    }

    public BusStop(
        string stopName,
        decimal latitude,
        decimal longitude)
    {
        if (string.IsNullOrWhiteSpace(stopName))
            throw new ArgumentException("Bus stop name is required.");

        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(
                nameof(latitude),
                "Latitude must be between -90 and 90.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(
                nameof(longitude),
                "Longitude must be between -180 and 180.");

        StopName = stopName.Trim();
        Latitude = latitude;
        Longitude = longitude;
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
