using FluentAssertions;
using NetShop.Domain.Entities;

namespace NetShop.UnitTest
{
	public class ProductTest
	{
		[Fact]
		public void Update_Works()
		{
			var p = new Product("A", 10, 1);
			p.Update("B", 20, 2);
			p.Name.Should().Be("B"); 
			p.Price.Should().Be(20); 
			p.Stock.Should().Be(2);
		}
	}
}