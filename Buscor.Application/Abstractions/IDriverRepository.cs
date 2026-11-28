
using Buscor.Domain.Entities;

namespace Buscor.Application.Abstractions;

public interface IDriverRepository
{
    Task<Driver?> GetByEntraIdentityAsync(
        Guid entraTenantId,
        Guid entraObjectId);

    Task<Driver?> GetByIdAsync(Guid id);
}

