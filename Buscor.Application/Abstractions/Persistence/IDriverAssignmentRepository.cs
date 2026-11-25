
using Buscor.Domain.Entities;

namespace Buscor.Application.Abstractions;

public interface IDriverAssignmentRepository
{
    Task<DriverAssignment?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<DriverAssignment>> GetByDriverIdAsync(
        Guid driverId);

    Task<IReadOnlyList<DriverAssignment>> GetByScheduleIdAsync(
        Guid scheduleId);

    Task<bool> ExistsActiveAssignmentAsync(
        Guid driverId, Guid scheduleId);

    Task AddAsync(DriverAssignment assignment);

    Task UpdateAsync(DriverAssignment assignment);
}