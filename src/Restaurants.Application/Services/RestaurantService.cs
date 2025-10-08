using System;
using Restaurants.Application.ServiceContracts;
using Restaurants.Domain.Entities;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IUnitOfWork _unitOfWork;

    public RestaurantService(IUnitOfWork unitOfWork)
    {
        this._unitOfWork = unitOfWork;
    }
    public async Task<List<Restaurant>> GetAllRestaurantsAsync()
    {
        return await _unitOfWork.Restaurants.GetAllAsync();
    }

    public async Task<Restaurant?> GetRestaurantByIdAsync(int id)
    {
        return await _unitOfWork.Restaurants.GetByIdAsync(id);
    }
}
