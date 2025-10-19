using System;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.ServiceContracts;
using Restaurants.Application.Services;

namespace Restaurants.Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        services.AddScoped<IRestaurantService, RestaurantService>();
        return services;
    }
}
