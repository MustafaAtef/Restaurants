using Microsoft.AspNetCore.Identity;

using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Database.Seeders;

public class RestaurantsSeeder
{
    private readonly AppDbContext _appDbContext;

    public RestaurantsSeeder(AppDbContext appDbContext)
    {
        this._appDbContext = appDbContext;
    }

    public async Task SeedAsync()
    {
        if (await _appDbContext.Database.CanConnectAsync().ConfigureAwait(false))
        {
            if (!_appDbContext.Restaurants.Any())
            {
                var restaurants = _getRestaurants();
                _appDbContext.Restaurants.AddRange(restaurants);
                await _appDbContext.SaveChangesAsync().ConfigureAwait(false);
            }
            if (!_appDbContext.Roles.Any())
            {
                var roles = _getUserRoles();
                _appDbContext.Roles.AddRange(roles);
                await _appDbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }
    }

    private List<Restaurant> _getRestaurants()
    {
        List<Restaurant> restaurants = [
            new()
            {
                Name = "KFC",
                Category = "Fast Food",
                Description =
                    "KFC (short for Kentucky Fried Chicken) is an American fast food restaurant chain headquartered in Louisville, Kentucky, that specializes in fried chicken.",
                ContactEmail = "contact@kfc.com",
                HasDelivery = true,
                Dishes =
                [
                    new()
                    {
                        Name = "Nashville Hot Chicken",
                        Description = "Nashville Hot Chicken (10 pcs.)",
                        Price = 10.30M,
                    },

                    new()
                    {
                        Name = "Chicken Nuggets",
                        Description = "Chicken Nuggets (5 pcs.)",
                        Price = 5.30M,
                    },
                ],
                Address = new()
                {
                    City = "London",
                    Street = "Cork St 5",
                    PostalCode = "WC2N 5DU"
                }
            },
            new()
            {
                Name = "McDonald",
                Category = "Fast Food",
                Description =
                    "McDonald's Corporation (McDonald's), incorporated on December 21, 1964, operates and franchises McDonald's restaurants.",
                ContactEmail = "contact@mcdonald.com",
                HasDelivery = true,
                Address = new Address()
                {
                    City = "London",
                    Street = "Boots 193",
                    PostalCode = "W1F 8SR"
                }
            }
        ];

        return restaurants;
    }

    private List<IdentityRole> _getUserRoles()
    {
        List<IdentityRole> roles = [
            new IdentityRole
            {
                Name = UserRoles.Admin,
                NormalizedName = UserRoles.Admin.ToUpper()
            },
            new IdentityRole
            {
                Name = UserRoles.User,
                NormalizedName = UserRoles.User.ToUpper()
            },
            new IdentityRole
            {
                Name = UserRoles.Owner,
                NormalizedName = UserRoles.Owner.ToUpper()
            },
        ];

        return roles;
    }
}
