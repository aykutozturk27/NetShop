using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetShop.Application.Features.Products.Commands.CreateProduct;
using NetShop.Application.Features.Products.Commands.DeleteProduct;
using NetShop.Application.Features.Products.Commands.UpdateProduct;
using NetShop.Application.Features.Products.Queries.GetProductById;
using NetShop.Application.Features.Products.Queries.GetProducts;

namespace NetShop.WebApi.Controllers
{
	[ApiController]
	[Route("api/v1/[controller]")]
	[Authorize]
	public class ProductsController : ControllerBase
	{
		private readonly IMediator _mediator;

		public ProductsController(IMediator mediator) => _mediator = mediator;

		[HttpGet]
		public async Task<IActionResult> List([FromQuery] GetProductsQuery q)
		{
			return Ok(await _mediator.Send(q));
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> Get(Guid id)
		{
			return Ok(await _mediator.Send(new GetProductByIdQuery(id)));
		}

		[Authorize(Policy = "AdminOnly")]
		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
		{
			await _mediator.Send(command);
			return Ok("Ürün başarıyla eklendi");
		}

		[Authorize(Policy = "AdminOnly")]
		[HttpPut("{id:guid}")]
		public async Task<IActionResult> Update([FromBody] UpdateProductCommand command)
		{
			await _mediator.Send(command);
			return Ok("Ürün başarıyla düzenlendi");
		}

		[Authorize(Policy = "AdminOnly")]
		[HttpDelete("{id:guid}")]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _mediator.Send(new DeleteProductCommand(id)); 
			return Ok("Ürün başarıyla silindi");
		}
	}
}
