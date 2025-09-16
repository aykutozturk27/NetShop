using NetShop.Core.Entities;

namespace NetShop.Domain.Entities
{
	public class Product : BaseEntity
	{
		public string Name { get; private set; }
		public decimal Price { get; private set; }
		public int Stock { get; private set; }

		private Product() { }

		public Product(string name, decimal price, int stock)
		{
			Name = name;
			Price = price;
			Stock = stock;
		}

		public void Update(string name, decimal price, int stock)
		{
			Name = name;
			Price = price;
			Stock = stock;
			UpdatedAt = DateTime.UtcNow;
		}
	}
}
