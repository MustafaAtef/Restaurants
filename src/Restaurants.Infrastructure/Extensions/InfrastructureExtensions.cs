using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;
using Restaurants.Infrastructure.Repositories;
namespace Restaurants.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppDbContext(configuration);
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
