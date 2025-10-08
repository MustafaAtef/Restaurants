using System;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbContext _context;

    public Repository(DbContext context)
    {
        this._context = context;
    }
    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<List<T>> GetAllAsync(Func<T, bool> predicate)
    {
        return await _context.Set<T>().Where(e => predicate(e)).ToListAsync();
    }

    public async Task<T?> GetAsync(Func<T, bool> predicate)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(e => predicate(e));
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }
    public void Add(T entity)
    {
        _context.Set<T>().Add(entity);
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }

    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }
}
