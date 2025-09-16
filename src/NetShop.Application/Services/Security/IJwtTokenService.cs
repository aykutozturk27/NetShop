using NetShop.Domain.Entities;

namespace NetShop.Application.Services.Security
{
	public interface IJwtTokenService
	{
		string Create(User user);
	}
}
