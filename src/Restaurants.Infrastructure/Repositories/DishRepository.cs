using Restaurants.Domain.Entities;
using Restaurants.Domain.RepositoryContracts;
using Restaurants.Infrastructure.Database;

namespace Restaurants.Infrastructure.Repositories;

public class DishRepository : Repository<Dish>, IDishRepository
{
    public DishRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
