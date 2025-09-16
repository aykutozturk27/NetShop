namespace NetShop.Application.Features.Orders.Models
{
	public sealed record OrderItemModel(Guid ProductId, int Quantity);
}
