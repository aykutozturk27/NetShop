using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NetShop.Core.Security;
using NetShop.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NetShop.Application.Services.Security
{
	public class JwtTokenService : IJwtTokenService
	{
		private readonly JwtOptions _opt;
		public JwtTokenService(IOptions<JwtOptions> opt) => _opt = opt.Value;

		public string Create(User user)
		{
			var claims = new[]
			{
				new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Role, user.Role)
			};

			var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.SigningKey)), SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(_opt.Issuer, _opt.Audience, claims, expires: DateTime.UtcNow.AddMinutes(_opt.ExpireMinutes), signingCredentials: credentials);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
