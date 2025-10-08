using System;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.ServiceContracts;

public interface IRestaurantService
{
    Task<List<Restaurant>> GetAllRestaurantsAsync();
    Task<Restaurant?> GetRestaurantByIdAsync(int id);
}
