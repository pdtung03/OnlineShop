using Microsoft.EntityFrameworkCore;
using OnlineShop.Models.Entities;

namespace OnlineShop.Models
{
	public class AppDbContext : DbContext
	{
		public DbSet<Product> Products { get; set; }
		public DbSet<Users> Users { get; set; }
		public DbSet<Orders> Orders { get; set; }
		public DbSet<OrderDetail> OrderDetails { get; set; }
		public DbSet<Category> Categories { get; set; }
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{ }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Orders>()
				.HasOne(o => o.Users)
				.WithMany(u => u.Orders)
				.HasForeignKey(o => o.UserId);

			modelBuilder.Entity<OrderDetail>()
				.HasOne(o => o.Orders)
				.WithMany(o => o.OrderDetails)
				.HasForeignKey(o => o.OrderId);
			modelBuilder.Entity<OrderDetail>()
				.HasOne(o => o.Product)
				.WithMany(p => p.OrderDetails)
				.HasForeignKey(o => o.ProductId);
			modelBuilder.Entity<Product>()
				.HasOne(c => c.Category)
				.WithMany(c => c.Products)
				.HasForeignKey(p => p.CategoryId);

		}
	}
}
