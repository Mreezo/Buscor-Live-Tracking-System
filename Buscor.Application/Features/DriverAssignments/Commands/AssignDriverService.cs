using Buscor.Application.Abstractions;
using Buscor.Domain.Entities;

namespace Buscor.Application.Features.DriverAssignments.Commands;

public class AssignDriverService
{
    private readonly IDriverRepository _driverRepository;
    private readonly IScheduleRepository _scheduleRepository;
    private readonly IDriverAssignmentRepository _assignmentRepository;

    public AssignDriverService(
        IDriverRepository driverRepository,
        IScheduleRepository scheduleRepository,
        IDriverAssignmentRepository assignmentRepository)
    {
        _driverRepository = driverRepository;
        _scheduleRepository = scheduleRepository;
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Guid> ExecuteAsync(
        Guid driverId,
        Guid scheduleId)
    {
        var driver = await _driverRepository
            .GetByIdAsync(driverId);

        if (driver is null)
            throw new KeyNotFoundException("Driver not found.");

        if (!driver.IsActive)
            throw new InvalidOperationException("Driver is inactive.");

        var schedule = await _scheduleRepository
            .GetByIdAsync(scheduleId);

        if (schedule is null)
            throw new KeyNotFoundException("Schedule not found.");

        if (!schedule.IsActive)
            throw new InvalidOperationException("Schedule is inactive.");

        var alreadyAssigned = await _assignmentRepository
            .ExistsActiveAssignmentAsync(driverId, scheduleId);

        if (alreadyAssigned)
            throw new InvalidOperationException(
                "Driver is already assigned to this schedule.");

        var assignment = new DriverAssignment(
            driverId,
            scheduleId);

        await _assignmentRepository.AddAsync(assignment);

        return assignment.Id;
    }
}
