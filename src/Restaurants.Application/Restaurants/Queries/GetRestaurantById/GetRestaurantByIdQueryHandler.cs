using System;
using AutoMapper;
using MediatR;
using Restaurants.Application.Dtos.Restaurants;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetRestaurantByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this._unitOfWork = unitOfWork;
        this._mapper = mapper;
    }
    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetAsync(r => r.Id == request.Id, "Dishes");
        if (restaurant == null)
        {
            throw new BadRequestException("Restaurant not found");
        }
        return _mapper.Map<RestaurantDto>(restaurant);
    }
}
