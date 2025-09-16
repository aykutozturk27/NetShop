using MediatR;
using NetShop.Application.Features.Orders.Dtos;

namespace NetShop.Application.Features.Orders.Queries.GetOrderById
{
	public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
}
