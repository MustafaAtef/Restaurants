using System;

namespace Restaurants.Domain.RepositoryContracts;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetAsync(Func<T, bool> predicate);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetAllAsync(Func<T, bool> predicate);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
