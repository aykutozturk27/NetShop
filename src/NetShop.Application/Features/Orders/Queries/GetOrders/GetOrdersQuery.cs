using MediatR;
using NetShop.Application.Features.Orders.Dtos;

namespace NetShop.Application.Features.Orders.Queries.GetOrders
{
	public sealed record GetOrdersQuery(Guid UserId, bool IsAdmin) : IRequest<List<OrderDto>>;
}
