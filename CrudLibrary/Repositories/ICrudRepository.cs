using System.Linq.Expressions;

namespace CrudLibrary.Repositories;

public interface ICrudRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    IQueryable<TEntity> Query(bool asNoTracking = true);

    Task<TEntity?> FindByIdAsync(TKey id, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Remove(TEntity entity);

    Task<int> CountAsync(IQueryable<TEntity> query, CancellationToken cancellationToken = default);

    Task<List<TEntity>> ToListAsync(IQueryable<TEntity> query, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
