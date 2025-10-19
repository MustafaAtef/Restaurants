using System;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.ServiceContracts;
using Restaurants.Application.Services;
using Restaurants.Application.Validators;

namespace Restaurants.Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddValidatorsFromAssemblyContaining<CreateRestaurantDtoValidator>();
        return services;
    }
}
