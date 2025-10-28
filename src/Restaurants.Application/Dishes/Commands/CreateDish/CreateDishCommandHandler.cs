using AutoMapper;

using MediatR;

using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler : IRequestHandler<CreateDishCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateDishCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<int> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.RestaurantId).ConfigureAwait(false);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        var dish = _mapper.Map<Dish>(request);
        dish.Restaurant = restaurant;
        _unitOfWork.Dishes.Add(dish);
        await _unitOfWork.SaveChangesAsync().ConfigureAwait(false);
        return dish.Id;
    }
}
