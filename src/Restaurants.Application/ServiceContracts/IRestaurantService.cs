
using Restaurants.Application.Dtos.Restaurants;

namespace Restaurants.Application.ServiceContracts;

public interface IRestaurantService
{
    Task<List<RestaurantDto>> GetAllRestaurantsAsync();
    Task<RestaurantDto?> GetRestaurantByIdAsync(int id);
    Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto createRestaurantDto);
}
