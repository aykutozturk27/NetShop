namespace NetShop.Core.Abstractions.Repositories
{
	public interface IRepository<TEntity, TId> where TEntity : class
	{
		IQueryable<TEntity> Query();
		ValueTask<TEntity?> GetByIdAsync(TId id, CancellationToken ct = default);
		Task AddAsync(TEntity entity, CancellationToken ct = default);
		void Update(TEntity entity);
		void Remove(TEntity entity);
	}
}
