
using Buscor.Application.Abstractions.Persistence;
using Buscor.Infrastructure.Persistence;
using Buscor.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Buscor.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register our database context
        services.AddDbContext<BuscorDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("BuscorDatabase")));

        // Register repository implementation
        services.AddScoped<ITripRepository, TripRepository>();

        return services;
    }
}
