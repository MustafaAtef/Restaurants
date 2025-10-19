using System;
using AutoMapper;
using MediatR;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Dishes.Queries.GetAllDishes;

public class GetAllDishesQueryHandler : IRequestHandler<GetAllDishesQuery, List<DishDto>>
{
    private readonly AutoMapper.IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllDishesQueryHandler(AutoMapper.IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<List<DishDto>> Handle(GetAllDishesQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetAsync(r => r.Id == request.RestaurantId, "Dishes");
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        return _mapper.Map<List<DishDto>>(restaurant.Dishes);
    }
}
