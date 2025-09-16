namespace NetShop.Application.Features.Orders.Dtos
{
	public class OrderDto
	{
		public Guid Id { get; set; }
		public Guid UserId { get; set; }
		public string Status { get; set; }
		public DateTime CreatedAt { get; set; }
		public List<OrderItemDto> Items { get; set; }
	}
}
