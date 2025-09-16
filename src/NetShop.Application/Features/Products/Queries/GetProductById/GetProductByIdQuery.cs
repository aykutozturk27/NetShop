using MediatR;
using NetShop.Application.Features.Products.Dtos;

namespace NetShop.Application.Features.Products.Queries.GetProductById
{
	public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
}
