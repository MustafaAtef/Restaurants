using System;
using System.Linq.Expressions;

namespace Restaurants.Domain.RepositoryContracts;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate, string? includes = null);
    Task<List<T>> GetAllAsync(string? includes = null);
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>> predicate, string? includes = null);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
