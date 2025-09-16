using AutoMapper;
using NetShop.Application.Features.Orders.Dtos;
using NetShop.Application.Features.Products.Dtos;
using NetShop.Domain.Entities;

namespace NetShop.Application.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			CreateMap<Product, ProductDto>();
			CreateMap<Order, OrderDto>();
			CreateMap<OrderItem, OrderItemDto>();
		}
	}
}
