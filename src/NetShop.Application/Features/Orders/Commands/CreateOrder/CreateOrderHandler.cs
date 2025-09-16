using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Exceptions;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Orders.Commands.CreateOrder
{
	public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
	{
		private readonly IRepository<Order, Guid> _orderRepository;
		private readonly IRepository<Product, Guid> _productRepository;
		private readonly IUnitOfWork _uow;

		public CreateOrderHandler(IRepository<Order, Guid> repo, IRepository<Product, Guid> productRepo, IUnitOfWork uow)
		{
			_orderRepository = repo;
			_productRepository = productRepo;
			_uow = uow;
		}

		public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
		{
			var items = new List<OrderItem>();

			foreach (var item in request.Items)
			{
				var product = await _productRepository.Query().FirstOrDefaultAsync(p => p.Id == item.ProductId, ct);
				if (product is null) 
					throw new BusinessException($"Product {item.ProductId} not found");

				if (product.Stock < item.Quantity)
					throw new BusinessException($"Not enough stock for {product.Name}");

				product.Update(product.Name, product.Price, product.Stock - item.Quantity);
				items.Add(new OrderItem(item.ProductId, item.Quantity, product.Price));
			}

			var order = new Order(request.UserId, items);
			await _orderRepository.AddAsync(order, ct);
			await _uow.SaveChangesAsync(ct);
			return order.Id;
		}
	}
}
