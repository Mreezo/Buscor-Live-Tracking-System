using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class Bus
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string FleetNumber { get; private set; } = string.Empty;

    public string RegistrationNumber { get; private set; } = string.Empty;

    public int PassengerCapacity { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Bus()
    {
    }

    public Bus(
        string fleetNumber,
        string registrationNumber,
        int passengerCapacity)
    {
        if (string.IsNullOrWhiteSpace(fleetNumber))
            throw new ArgumentException("Fleet number is required.");

        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ArgumentException("Registration number is required.");

        if (passengerCapacity <= 0)
            throw new ArgumentException("Passenger capacity must be greater than zero.");

        FleetNumber = fleetNumber.Trim();
        RegistrationNumber = registrationNumber.Trim();
        PassengerCapacity = passengerCapacity;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}

