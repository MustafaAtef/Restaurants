using Restaurants.Application.Users.Services;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Application.Interfaces;

namespace Restaurants.Infrastructure.Authorization.Services;

public class RestaurantAuthorizationService : IRestaurantAuthorizationService
{
    private readonly IUserService userService;

    public RestaurantAuthorizationService(IUserService userService)
    {
        this.userService = userService;
    }
    public bool Authorize(Restaurant restaurant, RestaurantOperations operation)
    {
        var user = userService.GetCurrentUser() ?? throw new UnAuthenticatedException("User is not authenticated");
        if (operation == RestaurantOperations.Read)
        {
            return true;
        }

        if (operation == RestaurantOperations.Create && user.IsInRole(UserRoles.Owner))
        {
            return true;
        }

        if (operation == RestaurantOperations.Delete && user.IsInRole(UserRoles.Admin))
        {
            return true;
        }

        if (operation == RestaurantOperations.Update || operation == RestaurantOperations.Delete && restaurant.OwnerId != user.Id.ToString())
        {
            return true;
        }
        return false;
    }
}
