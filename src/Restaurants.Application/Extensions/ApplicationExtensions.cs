using FluentValidation;

using Microsoft.Extensions.DependencyInjection;

using Restaurants.Application.Users.Services;

namespace Restaurants.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationExtensions).Assembly;
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
