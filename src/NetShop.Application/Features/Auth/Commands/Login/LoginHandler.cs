using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NetShop.Application.Services.Security;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Auth.Commands.Login
{
	public sealed class LoginHandler : IRequestHandler<LoginCommand, string>
	{
		private readonly IRepository<User, Guid> _repo;
		private readonly IPasswordHasher<User> _hasher;
		private readonly IJwtTokenService _jwt;
		public LoginHandler(IRepository<User, Guid> repo, IPasswordHasher<User> hasher, IJwtTokenService jwt)
			=> (_repo, _hasher, _jwt) = (repo, hasher, jwt);

		public async Task<string> Handle(LoginCommand req, CancellationToken ct)
		{
			var user = await _repo.Query().FirstOrDefaultAsync(u => u.Email == req.Email, ct)
					   ?? throw new UnauthorizedAccessException("Invalid credentials");

			var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) != PasswordVerificationResult.Failed;

			if (!result) throw new UnauthorizedAccessException("Invalid credentials");

			return _jwt.Create(user);
		}
	}
}
