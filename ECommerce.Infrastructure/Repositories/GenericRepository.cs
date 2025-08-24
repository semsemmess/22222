using System.Linq.Expressions;
using ECommerce.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
	private readonly DbContext _dbContext;
	private readonly DbSet<TEntity> _dbSet;

	public GenericRepository(DbContext dbContext)
	{
		_dbContext = dbContext;
		_dbSet = _dbContext.Set<TEntity>();
	}

	public async Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
	{
		return await _dbSet.FindAsync(new[] { id }, cancellationToken);
	}

	public async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return await _dbSet.ToListAsync(cancellationToken);
	}

	public async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
	{
		return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
	}

	public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
	{
		await _dbSet.AddAsync(entity, cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
	{
		await _dbSet.AddRangeAsync(entities, cancellationToken);
	}

	public void Update(TEntity entity)
	{
		_dbSet.Update(entity);
	}

	public void Remove(TEntity entity)
	{
		_dbSet.Remove(entity);
	}

	public void RemoveRange(IEnumerable<TEntity> entities)
	{
		_dbSet.RemoveRange(entities);
	}
}