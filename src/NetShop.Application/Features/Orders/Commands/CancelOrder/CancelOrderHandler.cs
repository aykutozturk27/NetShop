using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Exceptions;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Orders.Commands.CancelOrder
{
	public sealed class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
	{
		private readonly IRepository<Order, Guid> _repository;
		private readonly IUnitOfWork _uow;

		public CancelOrderHandler(IRepository<Order, Guid> repo, IUnitOfWork uow)
		{
			_repository = repo;
			_uow = uow;
		}

		public async Task Handle(CancelOrderCommand request, CancellationToken ct)
		{
			var order = await _repository.Query().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);

			if (order is null) 
				throw new BusinessException("Order not found");

			if (!request.IsAdmin && order.UserId != request.UserId) 
				throw new UnauthorizedAccessException();

			order.Cancel();
			_repository.Update(order);
			await _uow.SaveChangesAsync(ct);
		}
	}
}
