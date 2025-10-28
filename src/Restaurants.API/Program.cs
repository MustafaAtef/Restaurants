using Restaurants.API.Extensions;
using Restaurants.API.Middlewares;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Database.Seeders;
using Restaurants.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.AddPresentationServices();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var restaurantsSeeder = scope.ServiceProvider.GetRequiredService<RestaurantsSeeder>();
    await restaurantsSeeder.SeedAsync().ConfigureAwait(false);
}

app.UseGlobalErrorHandling();

// Enable Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SocialMediaAPI v1"));
}
app.UseAuthentication();
app.UseAuthorization();
app.MapGroup("/api/identity").WithTags("Identity").MapIdentityApi<User>();
app.MapControllers();

app.Run();
