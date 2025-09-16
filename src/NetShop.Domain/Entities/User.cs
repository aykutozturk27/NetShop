using NetShop.Core.Entities;

namespace NetShop.Domain.Entities
{
	public class User : BaseEntity
	{
		public string Email { get; private set; }
		public string PasswordHash { get; private set; }
		public string Role { get; private set; }

		private User() { }

		public User(string email, string passwordHash, string role)
		{
			Email = email;
			PasswordHash = passwordHash;
			Role = role;
		}
	}
}
