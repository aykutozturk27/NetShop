using NetShop.Core.Entities;
using NetShop.Core.Exceptions;
using NetShop.Domain.Enums;

namespace NetShop.Domain.Entities
{
	public class Order : BaseEntity
	{
		public Guid UserId { get; private set; }
		public OrderStatus Status { get; private set; } = OrderStatus.Pending;
		public List<OrderItem> Items { get; private set; } = new();

		private Order() { }

		public Order(Guid userId, List<OrderItem> items)
		{
			UserId = userId;
			Items = items;
		}

		public void Cancel()
		{
			if (Status == OrderStatus.Shipped)
				throw new BusinessException("Shipped order cannot be cancelled");
			Status = OrderStatus.Cancelled;
		}
	}
}
