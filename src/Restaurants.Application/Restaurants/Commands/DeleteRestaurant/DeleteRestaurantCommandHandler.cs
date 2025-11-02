using MediatR;

using Restaurants.Domain.Exceptions;
using Restaurants.Application.Interfaces;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRestaurantAuthorizationService restaurantAuthorizationService;

    public DeleteRestaurantCommandHandler(IUnitOfWork unitOfWork, IRestaurantAuthorizationService restaurantAuthorizationService)
    {
        _unitOfWork = unitOfWork;
        this.restaurantAuthorizationService = restaurantAuthorizationService;
    }
    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Id).ConfigureAwait(false);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        if (!restaurantAuthorizationService.Authorize(restaurant, Domain.Constants.RestaurantOperations.Delete))
        {
            throw new UnAuthorizedException("Restaurant owner only can delete the restaurant");
        }
        _unitOfWork.Restaurants.Delete(restaurant);
        await _unitOfWork.SaveChangesAsync().ConfigureAwait(false);
    }
}
