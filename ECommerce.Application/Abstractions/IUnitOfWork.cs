using ECommerce.Core;

namespace ECommerce.Application.Abstractions;

public interface IUnitOfWork : IAsyncDisposable
{
	IGenericRepository<User> Users { get; }
	IGenericRepository<Product> Products { get; }
	IGenericRepository<Order> Orders { get; }
	IGenericRepository<OrderProduct> OrderProducts { get; }
	IGenericRepository<MaintenanceWindow> MaintenanceWindows { get; }
	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}