namespace OnlineShop.Models.Entities
{
	public class Users
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
		public string PhoneNumber { get; set; }
		public DateTime CreatedAt { get; set; }
		public string Role { get; set; } 
		public ICollection<Orders> Orders { get; set; }
	}
}
