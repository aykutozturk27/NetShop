using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Application.Features.Orders.Dtos;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Orders.Queries.GetOrders
{
	public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>
	{
		private readonly IRepository<Order, Guid> _repo;
		private readonly IMapper _mapper;

		public GetOrdersQueryHandler(IRepository<Order, Guid> repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}

		public async Task<List<OrderDto>> Handle(GetOrdersQuery request, CancellationToken ct)
		{
			IQueryable<Order> query = _repo.Query();

			if (!request.IsAdmin)
				query = query.Where(o => o.UserId == request.UserId);

			query = query.Include(o => o.Items); 

			return await query
				.ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
				.ToListAsync(ct);
		}
	}
}
