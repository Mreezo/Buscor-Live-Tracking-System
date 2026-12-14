using Buscor.Domain.Entities;

namespace Buscor.Application.Abstractions.Persistence
{
    public interface ITripRepository
    {
        Task<Trip?> GetByIdAsync(
            Guid tripId,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Trip trip,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            Guid scheduleId,
            DateOnly tripDate,
            CancellationToken cancellationToken = default);
    }
}
