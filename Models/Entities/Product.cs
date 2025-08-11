using System.ComponentModel;

namespace OnlineShop.Models.Entities
{
	public class Product
	{
		public	Guid Id { get; set; }
		public string Name { get; set; } 
		public string Description { get; set; }
		public decimal Price { get; set; }
		public string ImageUrl { get; set; }
		public int Stock { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }
		public bool IsActive { get; set; }
		public int CategoryId { get; set; }
		public Category Category { get; set; } 
		public ICollection<OrderDetail> OrderDetails { get; set; }

	}
}
