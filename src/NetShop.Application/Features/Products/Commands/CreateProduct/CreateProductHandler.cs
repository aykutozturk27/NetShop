using MediatR;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Domain.Entities;

namespace NetShop.Application.Features.Products.Commands.CreateProduct
{
	public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
	{
		private readonly IRepository<Product, Guid> _repository;
		private readonly IUnitOfWork _uow;

		public CreateProductHandler(IRepository<Product, Guid> repo, IUnitOfWork uow)
		{
			_repository = repo;
			_uow = uow;
		}

		public async Task<Guid> Handle(CreateProductCommand request, CancellationToken ct)
		{
			var entity = new Product(request.Name, request.Price, request.Stock);
			await _repository.AddAsync(entity, ct);
			await _uow.SaveChangesAsync(ct);
			return entity.Id;
		}
	}
}
