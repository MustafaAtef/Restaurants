using AutoMapper;

using MediatR;

using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Dishes.Queries.GetDishById;

public class GetDishByIdHandler : IRequestHandler<GetDishByIdQuery, DishDto>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetDishByIdHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<DishDto> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetAsync(r => r.Id == request.RestaurantId).ConfigureAwait(false);
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        var dish = await _unitOfWork.Dishes.GetAsync(d => d.Id == request.DishId && d.RestaurantId == request.RestaurantId).ConfigureAwait(false);
        if (dish == null)
        {
            throw new BadRequestException("Dish not found");
        }
        return _mapper.Map<DishDto>(dish);
    }
}
