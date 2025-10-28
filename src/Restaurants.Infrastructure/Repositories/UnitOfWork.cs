using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;

namespace Restaurants.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _appDbContext;

    public UnitOfWork(AppDbContext appDbContext)
    {
        this._appDbContext = appDbContext;
    }
    private IRestaurantRepository? _restaurantRepository;

    public IRestaurantRepository Restaurants
    {
        get
        {
            if (_restaurantRepository == null)
            {
                _restaurantRepository = new RestaurantRepository(_appDbContext);
            }
            return _restaurantRepository;
        }
    }

    private IDishRepository? _dishRepository;

    public IDishRepository Dishes
    {
        get
        {
            if (_dishRepository == null)
            {
                _dishRepository = new DishRepository(_appDbContext);
            }
            return _dishRepository;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _appDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
}
