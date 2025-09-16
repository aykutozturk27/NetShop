using MediatR;

namespace NetShop.Application.Features.Orders.Commands.CancelOrder
{
	public sealed record CancelOrderCommand(Guid OrderId, Guid UserId, bool IsAdmin) : IRequest;
}
