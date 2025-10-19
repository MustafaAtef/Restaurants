using MediatR;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRestaurantCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Id);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        _unitOfWork.Restaurants.Delete(restaurant);
        await _unitOfWork.SaveChangesAsync();
    }
}
