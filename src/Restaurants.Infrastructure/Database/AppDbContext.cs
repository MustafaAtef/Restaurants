using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Database.Seeders;

namespace Restaurants.Infrastructure.Database;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext()
    {

    }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Restaurant>().OwnsOne(r => r.Address);
    }

    public DbSet<Restaurant> Restaurants
    {
        get; set;
    }
    public DbSet<Dish> Dishes
    {
        get; set;
    }

}

public static class ApplicationDbContextExtensions
{
    public static IServiceCollection AddAppDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<RestaurantsSeeder>();
        return services;
    }
}
