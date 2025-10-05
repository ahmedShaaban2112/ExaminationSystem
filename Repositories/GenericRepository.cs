using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExaminationSystem.Repositories;

public class GenericRepository<T> where T : BaseModel
{
    protected Context _context;
    protected DbSet<T> _dbSet;

    public GenericRepository()
    {
        _context = new Context();
        _dbSet = _context.Set<T>();
    }

    public IQueryable<T> GetAll()
    {
        return _dbSet.Where(x => !x.Deleted);
    }

    public IQueryable<T> Get(Expression<Func<T,bool>> expression)
    {
        return GetAll().Where(expression);
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet
            .SingleOrDefaultAsync(x => x.Id == id && !x.Deleted);
    }

    public async Task<T?> GetByIdWithTrackingAsync(int id)
    {
        return await _dbSet.AsTracking()
            .SingleOrDefaultAsync(x => x.Id == id && !x.Deleted);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void UpdateInclude(T entity, params Expression<Func<T, object>>[] updatedProperties)
    {
        _dbSet.Attach(entity);

        foreach (var property in updatedProperties)
        {
            _context.Entry(entity).Property(property).IsModified = true;
        }
    }

    public void UpdateExclude(T entity, params Expression<Func<T, object>>[] excludedProperties)
    {
        _dbSet.Attach(entity);

        var entry = _context.Entry(entity);

        foreach (var property in entry.Properties)
        {
            property.IsModified = true;
        }

        foreach (var property in excludedProperties)
        {
            entry.Property(property).IsModified = false;
        }
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdWithTrackingAsync(id);
        if (entity != null)
            entity.Deleted = true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _dbSet.AnyAsync(x => x.Id == id && !x.Deleted);
    }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

}