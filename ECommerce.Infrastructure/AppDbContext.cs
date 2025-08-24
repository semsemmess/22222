using ECommerce.Core;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<User> Users => Set<User>();
	public DbSet<Product> Products => Set<Product>();
	public DbSet<Order> Orders => Set<Order>();
	public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();
	public DbSet<MaintenanceWindow> MaintenanceWindows => Set<MaintenanceWindow>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<User>(entity =>
		{
			entity.HasKey(u => u.Id);
			entity.HasIndex(u => u.Email).IsUnique();
			entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
			entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
			entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
			entity.Property(u => u.PhoneNumber).HasMaxLength(30);
			entity.Property(u => u.Password).IsRequired();
		});

		modelBuilder.Entity<Product>(entity =>
		{
			entity.HasKey(p => p.Id);
			entity.Property(p => p.ProductName).IsRequired().HasMaxLength(200);
			entity.Property(p => p.Price).HasPrecision(18, 2);
			entity.Property(p => p.StockQuantity).IsRequired();
		});

		modelBuilder.Entity<Order>(entity =>
		{
			entity.HasKey(o => o.Id);
			entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
			entity.HasOne(o => o.Customer)
				.WithMany(c => c.Orders)
				.HasForeignKey(o => o.CustomerId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<OrderProduct>(entity =>
		{
			entity.HasKey(op => new { op.OrderId, op.ProductId });
			entity.HasOne(op => op.Order)
				.WithMany(o => o.OrderProducts)
				.HasForeignKey(op => op.OrderId);
			entity.HasOne(op => op.Product)
				.WithMany(p => p.OrderProducts)
				.HasForeignKey(op => op.ProductId);
		});

		modelBuilder.Entity<MaintenanceWindow>(entity =>
		{
			entity.HasKey(m => m.Id);
		});
	}
}