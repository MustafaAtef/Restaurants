using AutoMapper;

using MediatR;

using Restaurants.Application.Users.Services;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Application.Interfaces;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRestaurantAuthorizationService restaurantAuthorizationService;
    private readonly IUserService userService;

    public CreateRestaurantHandler(IMapper mapper, IUnitOfWork unitOfWork, IRestaurantAuthorizationService restaurantAuthorizationService, IUserService userService)
    {
        this._mapper = mapper;
        this._unitOfWork = unitOfWork;
        this.restaurantAuthorizationService = restaurantAuthorizationService;
        this.userService = userService;
    }
    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var user = userService.GetCurrentUser() ?? throw new UnAuthenticatedException("User not authenticated.");
        var restaurantExisted = await _unitOfWork.Restaurants.GetAsync(r => r.Name == request.Name).ConfigureAwait(false);
        if (restaurantExisted != null)
        {
            throw new UniqueException("Restaurant with the same name already exists.");
        }
        var restaurantEntity = _mapper.Map<Restaurant>(request);
        if (!restaurantAuthorizationService.Authorize(restaurantEntity, RestaurantOperations.Create))
        {
            throw new UnAuthorizedException("Only owners can create restaurants.");
        }
        restaurantEntity.OwnerId = user.Id.ToString();
        _unitOfWork.Restaurants.Add(restaurantEntity);
        await _unitOfWork.SaveChangesAsync().ConfigureAwait(false);
        return restaurantEntity.Id;
    }
}
