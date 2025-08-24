namespace ECommerce.Core;

public enum Role
{
	Admin = 1,
	Customer = 2
}

public class User
{
	public int Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string PhoneNumber { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty; // Encrypted with Data Protection
	public Role Role { get; set; } = Role.Customer;

	public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Product
{
	public int Id { get; set; }
	public string ProductName { get; set; } = string.Empty;
	public decimal Price { get; set; }
	public int StockQuantity { get; set; }

	public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}

public class Order
{
	public int Id { get; set; }
	public DateTime OrderDate { get; set; } = DateTime.UtcNow;
	public decimal TotalAmount { get; set; }
	public int CustomerId { get; set; }
	public User? Customer { get; set; }

	public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}

public class OrderProduct
{
	public int OrderId { get; set; }
	public Order? Order { get; set; }
	public int ProductId { get; set; }
	public Product? Product { get; set; }
	public int Quantity { get; set; }
}

// Maintenance window table to toggle maintenance mode and control allowed time slots
public class MaintenanceWindow
{
	public int Id { get; set; }
	public bool IsMaintenanceEnabled { get; set; }
	public DateTime? StartUtc { get; set; }
	public DateTime? EndUtc { get; set; }
	public string? AllowedPathsCsv { get; set; }
}