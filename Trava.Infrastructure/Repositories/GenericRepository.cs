using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Trava.Domain.Entities.Base;
using Trava.Domain.Interfaces.Repositories;
using Trava.Infrastructure.Data;

namespace Trava.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Queryable()
    {
      return _dbSet.AsQueryable();
    }

    //public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    //public void Update(T entity) => _dbSet.Update(entity);

    //public void Delete(T entity) => _dbSet.Remove(entity);

    //public T Get(int id)
    //{
    //    return _dbSet.Find(id);
    //}

    //public List<T> Get()
    //{
    //    return _dbSet.ToList();
    //}
    //public async Task<List<T>> GetAsync()
    //{
    //    return await _dbSet.ToListAsync();
    //}

    //public IQueryable<T> Queryable()
    //{
    //    return _dbSet.AsQueryable();
    //}

    //public List<T> Find(Expression<Func<T, bool>> predicate)
    //{
    //    return _dbSet.Where(predicate).ToList();
    //}

    //public T FirstOrDefault(Expression<Func<T, bool>> predicate)
    //{
    //    return _dbSet.FirstOrDefault(predicate);
    //}

    //public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    //{
    //    return await _dbSet.FirstOrDefaultAsync(predicate);
    //}

    //public T SingleOrDefault(Expression<Func<T, bool>> predicate)
    //{
    //    return _dbSet.SingleOrDefault(predicate);
    //}

    //public async Task<T> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate)
    //{
    //    return await _dbSet.SingleOrDefaultAsync(predicate);
    //}

    //public void Add(T entity)
    //{
    //    _dbSet.Add(entity);
    //}

    //public void AddRange(IEnumerable<T> entities)
    //{
    //    _dbSet.AddRange(entities);
    //}

    //public void UpdateRange(IEnumerable<T> entities)
    //{
    //    _dbSet.UpdateRange(entities);
    //}

    //public void Remove(T entity)
    //{
    //    _dbSet.Remove(entity);
    //}

    //public void RemoveRange(IEnumerable<T> entities)
    //{
    //    _dbSet.RemoveRange(entities);
    //}


    //public async Task<T> GetByIdAsync(int id)
    //{
    //    return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    //}

    //public async Task<IReadOnlyList<T>> GetAllAsync()
    //{
    //    return await _dbSet.Where(e => !e.IsDeleted).ToListAsync();
    //}

    //public async Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize)
    //{
    //    return await _dbSet
    //        .Where(e => !e.IsDeleted)
    //        .Skip((page - 1) * pageSize)
    //        .Take(pageSize)
    //        .ToListAsync();
    //}


    //public async Task UpdateAsync(T entity)
    //{
    //    entity.UpdatedDate = DateTime.UtcNow;
    //    _dbSet.Update(entity);
    //}

    //public async Task DeleteAsync(T entity)
    //{
    //    entity.IsDeleted = true;
    //    entity.UpdatedDate = DateTime.UtcNow;
    //    _dbSet.Update(entity);
    //}

    //public async Task<int> CountAsync()
    //{
    //    return await _dbSet.CountAsync(e => !e.IsDeleted);
    //}

    //public async Task<bool> ExistsAsync(int id)
    //{
    //    return await _dbSet.AnyAsync(e => e.Id == id && !e.IsDeleted);
    //}

    //public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
    //{
    //    return await _dbSet.Where(predicate).Where(e => !e.IsDeleted).ToListAsync();
    //}

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.Where(e => !e.IsDeleted).ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize)
    {
        return await _dbSet
            .Where(e => !e.IsDeleted)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        entity.UpdatedDate = DateTime.UtcNow;
        _dbSet.Update(entity);
    }

    public async Task DeleteAsync(T entity)
    {
        entity.IsDeleted = true;
        entity.UpdatedDate = DateTime.UtcNow;
        _dbSet.Update(entity);
    }

    public async Task<int> CountAsync()
    {
        return await _dbSet.CountAsync(e => !e.IsDeleted);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _dbSet.AnyAsync(e => e.Id == id && !e.IsDeleted);
    }

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).Where(e => !e.IsDeleted).ToListAsync();
    }
}
