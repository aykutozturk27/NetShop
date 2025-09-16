using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Application.Features.Products.Dtos;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Exceptions;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Products.Queries.GetProductById
{
	public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
	{
		private readonly IRepository<Product, Guid> _repo;
		private readonly IMapper _mapper;

		public GetProductByIdQueryHandler(IRepository<Product, Guid> repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}

		public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken ct)
		{
			var product = await _repo.Query().FirstOrDefaultAsync(p => p.Id == request.Id, ct);
			if (product is null) 
				throw new BusinessException("Product not found");

			return _mapper.Map<ProductDto>(product);
		}
	}
}
