namespace OnlineShop.Models.Entities
{
	public class Orders
	{
		public Guid Id { get; set; }
		public Guid UserId { get; set; }
		public DateTime OrderDate { get; set; }
		public decimal TotalAmount { get; set; }
		public string Status { get; set; } 
		// e.g., Pending, Shipped, Delivered, Cancelled
		public string ShippingAddress { get; set; }
		public Users Users { get; set; }
		public ICollection<OrderDetail> OrderDetails { get; set; }

	}
}
