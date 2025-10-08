using Restaurants.Application.ServiceContracts;
using Restaurants.Application.Services;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;
using Restaurants.Infrastructure.Database.Seeders;
using Restaurants.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAppDbContext(builder.Configuration);
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var restaurantsSeeder = scope.ServiceProvider.GetRequiredService<RestaurantsSeeder>();
    await restaurantsSeeder.SeedAsync();
}

app.MapControllers();

app.Run();
