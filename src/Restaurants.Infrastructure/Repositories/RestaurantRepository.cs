using Microsoft.EntityFrameworkCore;

using Restaurants.Domain.Entities;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;

namespace Restaurants.Infrastructure.Repositories;

public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
{
    public RestaurantRepository(AppDbContext context) : base(context)
    {
    }

    private AppDbContext _appDbContext => (AppDbContext)_context;

    public async Task<int> CountRestaurantsByUserIdAsync(string userId)
    {

        return await _appDbContext.Set<Restaurant>().CountAsync(r => r.OwnerId == userId).ConfigureAwait(false);
    }
}
