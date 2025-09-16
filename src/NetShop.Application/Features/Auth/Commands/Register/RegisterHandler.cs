using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Auth.Commands.Register
{
	public sealed class RegisterHandler : IRequestHandler<RegisterCommand, Guid>
	{
		private readonly IRepository<User, Guid> _repo;
		private readonly IUnitOfWork _uow;
		private readonly IPasswordHasher<User> _hasher;
		public RegisterHandler(IRepository<User, Guid> repo, IUnitOfWork uow, IPasswordHasher<User> hasher)
			=> (_repo, _uow, _hasher) = (repo, uow, hasher);

		public async Task<Guid> Handle(RegisterCommand req, CancellationToken ct)
		{
			if (await _repo.Query().AnyAsync(u => u.Email == req.Email, ct))
				throw new InvalidOperationException("Email exists");

			var user = new User(req.Email, "", req.Role);
			var hash = _hasher.HashPassword(user, req.Password);

			typeof(User).GetProperty(nameof(User.PasswordHash))!.SetValue(user, hash);

			await _repo.AddAsync(user, ct);
			await _uow.SaveChangesAsync(ct);

			return user.Id;
		}
	}
}
