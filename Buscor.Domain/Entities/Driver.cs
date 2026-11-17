using System;
using System.Collections.Generic;
using System.Text;


namespace Buscor.Domain.Entities;

public class Driver
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public Guid? EntraObjectId { get; private set; }

    public Guid? EntraTenantId { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Driver()
    {
    }

    public Driver(
        string firstName,
        string lastName,
        string employeeNumber,
        string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.");

        if (string.IsNullOrWhiteSpace(employeeNumber))
            throw new ArgumentException("Employee number is required.");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required.");



        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        EmployeeNumber = employeeNumber.Trim();
        PhoneNumber = phoneNumber.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void LinkEntraAccount(
    Guid entraObjectId,
    Guid entraTenantId)
    {
        if (entraObjectId == Guid.Empty)
            throw new ArgumentException(
                "Entra object ID is required.");

        if (entraTenantId == Guid.Empty)
            throw new ArgumentException(
                "Entra tenant ID is required.");

        if (EntraObjectId.HasValue || EntraTenantId.HasValue)
            throw new InvalidOperationException(
                "This driver already has a linked Entra account.");

        EntraObjectId = entraObjectId;
        EntraTenantId = entraTenantId;
    }
}

