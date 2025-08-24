using ECommerce.Application.Abstractions;
using ECommerce.Core;
using ECommerce.Infrastructure.Repositories;

namespace ECommerce.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
	private readonly AppDbContext _dbContext;

	public UnitOfWork(AppDbContext dbContext)
	{
		_dbContext = dbContext;
		Users = new GenericRepository<User>(_dbContext);
		Products = new GenericRepository<Product>(_dbContext);
		Orders = new GenericRepository<Order>(_dbContext);
		OrderProducts = new GenericRepository<OrderProduct>(_dbContext);
		MaintenanceWindows = new GenericRepository<MaintenanceWindow>(_dbContext);
	}

	public IGenericRepository<User> Users { get; }
	public IGenericRepository<Product> Products { get; }
	public IGenericRepository<Order> Orders { get; }
	public IGenericRepository<OrderProduct> OrderProducts { get; }
	public IGenericRepository<MaintenanceWindow> MaintenanceWindows { get; }

	public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		=> _dbContext.SaveChangesAsync(cancellationToken);

	public ValueTask DisposeAsync()
		=> _dbContext.DisposeAsync();
}