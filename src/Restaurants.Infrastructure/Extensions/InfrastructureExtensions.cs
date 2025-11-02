using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Restaurants.Application.Interfaces;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Authorization.Constants;
using Restaurants.Infrastructure.Authorization.Requirements;
using Restaurants.Infrastructure.Authorization.Services;
using Restaurants.Infrastructure.Database;
using Restaurants.Infrastructure.Repositories;
namespace Restaurants.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppDbContext(configuration);
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRestaurantAuthorizationService, RestaurantAuthorizationService>();
        services.AddAuthorizationCore(c =>
        {
            c.AddPolicy(PolicyNames.CreatedMultipleRestaurants, policy =>
            {
                policy.Requirements.Add(new CreatedMultipleRestaurantsRequirement(2));
            });
        });
        services.AddScoped<IAuthorizationHandler, CreatedMultipleRestaurantsRequirementHandler>();
        return services;
    }
}
