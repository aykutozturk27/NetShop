namespace NetShop.Core.Entities
{
	public class BaseEntity : IEntity
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public bool IsDeleted { get; set; } = false;
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedAt { get; set; }
		public string? UpdatedBy { get; set; }
	}
}
