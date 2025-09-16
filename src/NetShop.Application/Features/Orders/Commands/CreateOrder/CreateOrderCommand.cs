using MediatR;
using NetShop.Application.Features.Orders.Models;

namespace NetShop.Application.Features.Orders.Commands.CreateOrder
{
	public sealed record CreateOrderCommand(Guid UserId, List<OrderItemModel> Items) : IRequest<Guid>;
}
