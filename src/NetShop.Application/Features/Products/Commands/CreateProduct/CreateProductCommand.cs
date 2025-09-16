using MediatR;

namespace NetShop.Application.Features.Products.Commands.CreateProduct
{
	public sealed record CreateProductCommand(string Name, decimal Price, int Stock) : IRequest<Guid>;
}
