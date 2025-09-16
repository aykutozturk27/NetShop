using MediatR;
using NetShop.Application.Features.Products.Dtos;
using NetShop.Core.Pagination;

namespace NetShop.Application.Features.Products.Queries.GetProducts
{
	public record GetProductsQuery(int Page = 1, int PageSize = 20,
	string? Name = null, decimal? MinPrice = null, decimal? MaxPrice = null,
	string? Sort = "-updatedAt") : IRequest<PagedResult<ProductDto>>;
}
