using Microsoft.AspNetCore.Authorization;

using Restaurants.Application.Users.Services;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Infrastructure.Authorization.Requirements;

public class CreatedMultipleRestaurantsRequirementHandler : AuthorizationHandler<CreatedMultipleRestaurantsRequirement>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;

    public CreatedMultipleRestaurantsRequirementHandler(IUnitOfWork unitOfWork, IUserService usersService)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _userService = usersService ?? throw new ArgumentNullException(nameof(usersService));
    }
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CreatedMultipleRestaurantsRequirement requirement)
    {
        var user = _userService.GetCurrentUser();
        if (user is null)
        {
            context.Fail();
            return;
        }
        var restaurantCount = await _unitOfWork.Restaurants.CountRestaurantsByUserIdAsync(user.Id.ToString()).ConfigureAwait(false);
        if (restaurantCount > requirement.MinimumRestaurants)
        {
            context.Succeed(requirement);
            return;
        }

        context.Fail();
    }
}
