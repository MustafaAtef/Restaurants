using System;

namespace Restaurants.Domain.RepositoryContracts;

public interface IUnitOfWork
{
    IRestaurantRepository Restaurants { get; }
    Task<int> SaveChangesAsync();
}
