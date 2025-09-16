using MediatR;

namespace NetShop.Application.Features.Products.Commands.DeleteProduct
{
	public sealed record DeleteProductCommand(Guid Id) : IRequest;
}
