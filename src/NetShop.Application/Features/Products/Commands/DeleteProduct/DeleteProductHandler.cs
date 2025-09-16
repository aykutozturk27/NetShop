using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Products.Commands.DeleteProduct
{
	public sealed class DeleteProductHandler : IRequestHandler<DeleteProductCommand>
	{
		private readonly IRepository<Product, Guid> _repository;
		private readonly IUnitOfWork _uow;

		public DeleteProductHandler(IRepository<Product, Guid> repo, IUnitOfWork uow)
		{
			_repository = repo;
			_uow = uow;
		}

		public async Task Handle(DeleteProductCommand request, CancellationToken ct)
		{
			var entity = await _repository.Query().FirstOrDefaultAsync(x => x.Id == request.Id, ct);
			if (entity is null) throw new KeyNotFoundException("Product not found");

			_repository.Remove(entity);
			await _uow.SaveChangesAsync(ct);
		}
	}
}
