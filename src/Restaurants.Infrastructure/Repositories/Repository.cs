using System;
using System.Linq.Expressions;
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
    public async Task<List<T>> GetAllAsync(string? includes = null)
    {
        var query = _context.Set<T>().AsQueryable();
        if (!string.IsNullOrEmpty(includes))
        {
            query = query.Include(includes);
        }

        return await query.ToListAsync();
    }

    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>> predicate, string? includes = null)
    {
        var query = _context.Set<T>().AsQueryable();
        if (!string.IsNullOrEmpty(includes))
        {
            query = query.Include(includes);
        }
        return await query.Where(predicate).ToListAsync();

    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate, string? includes = null)
    {
        var query = _context.Set<T>().AsQueryable();
        if (!string.IsNullOrEmpty(includes))
        {
            query = query.Include(includes);
        }
        return await query.FirstOrDefaultAsync(predicate);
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
