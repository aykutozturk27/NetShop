using MediatR;

namespace NetShop.Application.Features.Auth.Commands.Register
{
	public sealed record RegisterCommand(string Email, string Password, string Role) : IRequest<Guid>;
}
