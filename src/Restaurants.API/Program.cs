using Restaurants.API.Middlewares;
using Restaurants.Application.Extensions;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;
using Restaurants.Infrastructure.Database.Seeders;
using Restaurants.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
.ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddAppDbContext(builder.Configuration);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddApplicationServices();
// Add Swagger/OpenAPI services
builder.Services.AddSwaggerGen();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var restaurantsSeeder = scope.ServiceProvider.GetRequiredService<RestaurantsSeeder>();
    await restaurantsSeeder.SeedAsync();
}

app.UseGlobalErrorHandling();

// Enable Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SocialMediaAPI v1"));
}

app.MapControllers();

app.Run();
