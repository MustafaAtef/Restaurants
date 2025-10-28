using MediatR;

using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, List<RestaurantDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AutoMapper.IMapper _mapper;

    public GetAllRestaurantsQueryHandler(IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<List<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var restaurants = await _unitOfWork.Restaurants.GetAllAsync("Dishes").ConfigureAwait(false);
        return _mapper.Map<List<RestaurantDto>>(restaurants);
    }
}
