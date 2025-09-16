using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetShop.Application.Features.Auth.Commands.Login;
using NetShop.Application.Features.Auth.Commands.Register;

namespace NetShop.WebApi.Controllers
{
	[ApiController]
	[Route("api/v1/[controller]")]
	[AllowAnonymous]
	public class AuthController : ControllerBase
	{
		private readonly IMediator _mediator;
		public AuthController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register(RegisterCommand cmd)
		{
			return Ok(await _mediator.Send(cmd));
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginCommand cmd)
		{
			return Ok(new { token = await _mediator.Send(cmd) });
		}
	}
}
