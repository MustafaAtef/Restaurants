using Microsoft.AspNetCore.Authorization;

namespace Restaurants.Infrastructure.Authorization.Requirements;

public class CreatedMultipleRestaurantsRequirement : IAuthorizationRequirement
{
    public CreatedMultipleRestaurantsRequirement(int minimumRestaurants)
    {
        MinimumRestaurants = minimumRestaurants;
    }

    public int MinimumRestaurants
    {
        get;
    }
}
