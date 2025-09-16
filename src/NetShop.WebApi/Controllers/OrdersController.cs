using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetShop.Application.Features.Orders.Commands.CancelOrder;
using NetShop.Application.Features.Orders.Commands.CreateOrder;
using NetShop.Application.Features.Orders.Queries.GetOrderById;
using NetShop.Application.Features.Orders.Queries.GetOrders;
using System.Security.Claims;

namespace NetShop.WebApi.Controllers
{
	[Route("api/v1/[controller]")]
	[ApiController]
	[Authorize]
	public class OrdersController : ControllerBase
	{
		private readonly IMediator _mediator;

		public OrdersController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		public async Task<IActionResult> List()
		{
			var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			var isAdmin = User.IsInRole("Admin");
			var result = await _mediator.Send(new GetOrdersQuery(userId, isAdmin));
			return Ok(result);
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> Get(Guid id)
		{
			return Ok(await _mediator.Send(new GetOrderByIdQuery(id)));
		}

		[HttpPut("{id:guid}/cancel")]
		public async Task<IActionResult> Cancel(Guid id)
		{
			var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			var isAdmin = User.IsInRole("Admin");
			await _mediator.Send(new CancelOrderCommand(id, userId, isAdmin));
			return Ok("Sipaiş başarıyla iptal edildi");
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
		{
			await _mediator.Send(command with { UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) });
			return Ok("Sipariş başarıyla eklendi");
		}
	}
}
