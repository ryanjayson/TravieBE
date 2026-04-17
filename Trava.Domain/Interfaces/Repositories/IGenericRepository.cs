using System.Linq.Expressions;
using Trava.Domain.Entities.Base;

namespace Trava.Domain.Interfaces.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    //Task<IReadOnlyList<T>> GetAllAsync();
    //Task<T?> GetByIdAsync(int id);
    //Task AddAsync(T entity);
    //void Update(T entity);
    //void Delete(T entity);

    //T Get(int id);
    //Task<T> GetAsync(int id);

    //List<T> Get();
    //Task<List<T>> GetAsync();
    IQueryable<T> Queryable();

    //List<T> Find(Expression<Func<T, bool>> predicate);

    //Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);

    //T FirstOrDefault(Expression<Func<T, bool>> predicate);
    //Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    //T SingleOrDefault(Expression<Func<T, bool>> predicate);
    //Task<T> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate);

    //void Add(T entity);

    //void AddRange(IEnumerable<T> entities);

    //void UpdateRange(IEnumerable<T> entities);

    //void Remove(T entity);
    //void RemoveRange(IEnumerable<T> entities);

    Task<T> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> GetPagedAsync(int page, int pageSize);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<int> CountAsync();
    Task<bool> ExistsAsync(int id);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
}
