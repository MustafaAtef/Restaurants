using Restaurants.Application.ServiceContracts;
using Restaurants.Domain.RepositoryContracts;
using AutoMapper;
using Restaurants.Application.Dtos.Restaurants;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RestaurantService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this._unitOfWork = unitOfWork;
        this._mapper = mapper;
    }

    public async Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto createRestaurantDto)
    {
        var restaurantExisted = await _unitOfWork.Restaurants.GetAsync(r => r.Name == createRestaurantDto.Name);
        if (restaurantExisted != null)
        {
            throw new UniqueException("Restaurant with the same name already exists.");
        }
        var restaurantEntity = _mapper.Map<Restaurant>(createRestaurantDto);
        _unitOfWork.Restaurants.Add(restaurantEntity);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<RestaurantDto>(restaurantEntity);
    }

    public async Task<List<RestaurantDto>> GetAllRestaurantsAsync()
    {
        var restaurants = await _unitOfWork.Restaurants.GetAllAsync("Dishes");
        return _mapper.Map<List<RestaurantDto>>(restaurants);
    }

    public async Task<RestaurantDto?> GetRestaurantByIdAsync(int id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetAsync(r => r.Id == id, "Dishes");
        return restaurant == null ? null : _mapper.Map<RestaurantDto>(restaurant);
    }
}
