using MediatR;

using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Dishes.Commands.DeleteDish;

public class DeleteDishCommandHandler : IRequestHandler<DeleteDishCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDishCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteDishCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.RestaurantId).ConfigureAwait(false);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found.");
        }
        var dish = await _unitOfWork.Dishes.GetAsync(d => d.Id == request.DishId && d.RestaurantId == request.RestaurantId).ConfigureAwait(false);
        if (dish == null)
        {
            throw new BadRequestException("Dish not found in the specified restaurant.");
        }
        _unitOfWork.Dishes.Delete(dish);
        await _unitOfWork.SaveChangesAsync().ConfigureAwait(false);
    }
}
