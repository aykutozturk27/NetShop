using Microsoft.EntityFrameworkCore;
using NetShop.Domain.Entities;

namespace NetShop.Infrastructure.Persistence
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}	

		public DbSet<User> Users { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<Order> Orders { get; set; }
		public DbSet<OrderItem> OrderItems { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			builder.Entity<User>(cfg =>
			{
				cfg.HasKey("Id");
				cfg.HasIndex(x => x.Email).IsUnique();
			});
			builder.Entity<Order>().OwnsMany(o => o.Items, cfg =>
			{
				cfg.WithOwner().HasForeignKey("OrderId");
				cfg.Property<Guid>("Id");
				cfg.HasKey("Id");
			});
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=localhost,1443;Database=NetShop;User Id=sa;Password=123456aA*;TrustServerCertificate=True");
		}
	}
}
