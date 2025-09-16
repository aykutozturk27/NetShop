using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Application.Features.Orders.Dtos;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Orders.Queries.GetOrderById
{
	public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
	{
		private readonly IRepository<Order, Guid> _repo;
		private readonly IMapper _mapper;

		public GetOrderByIdQueryHandler(IRepository<Order, Guid> repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}

		public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
		{
			var order = await _repo.Query()
				.Include(o => o.Items)
				.FirstOrDefaultAsync(o => o.Id == request.Id, ct);

			if (order is null)
				throw new KeyNotFoundException("Order not found");

			return _mapper.Map<OrderDto>(order);
		}
	}
}
