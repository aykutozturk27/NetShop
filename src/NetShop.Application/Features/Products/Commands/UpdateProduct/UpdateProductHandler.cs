using MediatR;
using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Exceptions;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Products.Commands.UpdateProduct
{
	public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand>
	{
		private readonly IRepository<Product, Guid> _repo;
		private readonly IUnitOfWork _uow;

		public UpdateProductHandler(IRepository<Product, Guid> repo, IUnitOfWork uow)
		{
			_repo = repo;
			_uow = uow;
		}

		public async Task Handle(UpdateProductCommand request, CancellationToken ct)
		{
			var entity = await _repo.Query().FirstOrDefaultAsync(x => x.Id == request.Id, ct);
			if (entity is null) 
				throw new BusinessException("Product not found");

			entity.Update(request.Name, request.Price, request.Stock);
			_repo.Update(entity);
			await _uow.SaveChangesAsync(ct);
		}
	}
}
