using AutoMapper;

using MediatR;

using Restaurants.Domain.Constants;
using Restaurants.Domain.Exceptions;
using Restaurants.Application.Interfaces;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IRestaurantAuthorizationService restaurantAuthorizationService;

    public UpdateRestaurantCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IRestaurantAuthorizationService restaurantAuthorizationService)
    {
        _mapper = mapper;
        this.restaurantAuthorizationService = restaurantAuthorizationService;
        _unitOfWork = unitOfWork;
    }
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Id).ConfigureAwait(false);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found.");
        }
        if (!restaurantAuthorizationService.Authorize(restaurant, RestaurantOperations.Update))
        {
            throw new UnAuthorizedException("Restaurant owner only can update the restaurant");
        }
        _mapper.Map(request, restaurant);
        _unitOfWork.Restaurants.Update(restaurant);
        await _unitOfWork.SaveChangesAsync().ConfigureAwait(false);
    }
}
