using Buscor.Domain.Entities;

namespace Buscor.Application.Abstractions;

public interface IScheduleRepository
{
    Task<Schedule?> GetByIdAsync(Guid id);
}