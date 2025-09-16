using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Application.Features.Products.Dtos;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Pagination;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Products.Queries.GetProducts
{
	public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
	{
		private readonly IRepository<Product, Guid> _repository; 
		private readonly IMapper _mapper;

		public GetProductsQueryHandler(IRepository<Product, Guid> repo, IMapper mapper) 
		{ 
			_repository = repo; 
			_mapper = mapper; 
		}

		public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery getProductsQuery, CancellationToken ct)
		{
			var query = _repository.Query().AsNoTracking();
			if (!string.IsNullOrWhiteSpace(getProductsQuery.Name))
				query = query.Where(p => EF.Functions.Like(p.Name.Trim(), $"%{getProductsQuery.Name.Trim()}%"));
			if (getProductsQuery.MinPrice is { } min) query = query.Where(p => p.Price >= min);
			if (getProductsQuery.MaxPrice is { } max) query = query.Where(p => p.Price <= max);

			// sort
			var desc = (getProductsQuery.Sort ?? "-updatedAt").StartsWith("-");
			var field = (getProductsQuery.Sort ?? "-updatedAt").TrimStart('-').ToLower();
			query = field switch
			{
				"name" => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
				"price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
				_ => desc ? query.OrderByDescending(p => p.UpdatedAt) : query.OrderBy(p => p.UpdatedAt)
			};

			var total = await query.CountAsync(ct);
			var items = await query.Skip((getProductsQuery.Page - 1) * getProductsQuery.PageSize).Take(getProductsQuery.PageSize)
				.ProjectTo<ProductDto>(_mapper.ConfigurationProvider).ToListAsync(ct);

			return new(items, total, getProductsQuery.Page, getProductsQuery.PageSize);
		}
	}
}
