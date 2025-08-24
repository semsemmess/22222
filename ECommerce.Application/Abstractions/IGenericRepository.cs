using System.Linq.Expressions;

namespace ECommerce.Application.Abstractions;

public interface IGenericRepository<TEntity> where TEntity : class
{
	Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
	Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
	Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
	Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
	void Update(TEntity entity);
	void Remove(TEntity entity);
	void RemoveRange(IEnumerable<TEntity> entities);
}