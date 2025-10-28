namespace Restaurants.Domain.RepositoryContracts;

public interface IUnitOfWork
{
    IRestaurantRepository Restaurants
    {
        get;
    }
    IDishRepository Dishes
    {
        get;
    }
    Task<int> SaveChangesAsync();
}
