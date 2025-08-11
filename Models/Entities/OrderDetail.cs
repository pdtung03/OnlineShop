namespace OnlineShop.Models.Entities
{
	public class OrderDetail
	{
		public int OrderDetailId { get; set; }
		public Guid OrderId { get; set; }
		public Guid ProductId { get; set; }
		public int Quantity { get; set; }
		public decimal Price { get; set; } 
		public decimal TotalPrice => Quantity * Price; 
		public Orders Orders { get; set; }
		public Product Product { get; set; }	
	}
}
