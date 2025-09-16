using Microsoft.EntityFrameworkCore;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Infrastructure.Persistence;

namespace NetShop.Infrastructure.Repositories
{
	public class EfRepository<TEntity, TId> : IRepository<TEntity, TId> where TEntity : class
	{
		private readonly AppDbContext _context; 
		private readonly DbSet<TEntity> _dbSet;

		public EfRepository(AppDbContext context) 
		{ 
			_context = context; 
			_dbSet = _context.Set<TEntity>(); 
		}

		public IQueryable<TEntity> Query() => _dbSet.AsQueryable();

		public ValueTask<TEntity?> GetByIdAsync(TId id, CancellationToken ct = default)
		{
			return _dbSet.FindAsync(new object[] { id! }, ct);
		}

		public Task AddAsync(TEntity entity, CancellationToken ct = default) 
		{ 
			_dbSet.Add(entity); 
			return Task.CompletedTask; 
		}
		public void Update(TEntity entity)
		{
			_dbSet.Update(entity);
		}

		public void Remove(TEntity entity)
		{
			_dbSet.Remove(entity);
		}
	}
}
