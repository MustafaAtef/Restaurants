using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Database;

namespace Restaurants.API.Extensions;

public static class PresentationExtensions
{
    public static void AddPresentationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
        // Add Swagger/OpenAPI services
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("BearerAuth", new OpenApiSecurityScheme
            {
                Scheme = "Bearer",
                Type = SecuritySchemeType.Http
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "BearerAuth",
                    Type = ReferenceType.SecurityScheme
                }
            },
            new List<string>()
        }
            });
        });


        builder.Services.AddIdentityApiEndpoints<User>()
        .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        builder.Services.AddAuthentication(IdentityConstants.BearerScheme);
    }
}
