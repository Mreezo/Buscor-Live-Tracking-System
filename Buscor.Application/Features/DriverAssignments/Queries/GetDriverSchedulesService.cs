using Buscor.Application.Abstractions;
using Buscor.Application.DTOs;

namespace Buscor.Application.Features.DriverAssignments.Queries;

public class GetDriverSchedulesService
{
    private readonly IDriverAssignmentRepository _assignmentRepository;

    public GetDriverSchedulesService(
        IDriverAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<IReadOnlyList<DriverScheduleDto>>
        ExecuteAsync(Guid driverId)
    {
        if (driverId == Guid.Empty)
        {
            throw new ArgumentException("Driver ID is required.");
        }

        return await _assignmentRepository
            .GetAssignedSchedulesAsync(driverId);
    }
}