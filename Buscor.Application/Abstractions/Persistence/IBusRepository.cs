using System;
using System.Collections.Generic;
using System.Text;
using Buscor.Domain.Entities;

namespace Buscor.Application.Abstractions.Persistence
{
    public interface IBusRepository
    {
        Task<Bus?> GetByIdAsync(
            Guid busId,
            CancellationToken cancellationToken = default);
    }
}
