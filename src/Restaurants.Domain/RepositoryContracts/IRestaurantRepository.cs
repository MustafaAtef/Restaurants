using Restaurants.Domain.Entities;

namespace Restaurants.Domain.RepositoryContracts;

public interface IRestaurantRepository : IRepository<Restaurant>
{
    public Task<int> CountRestaurantsByUserIdAsync(string userId);
}
