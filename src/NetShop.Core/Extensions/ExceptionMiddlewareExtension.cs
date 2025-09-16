using Microsoft.AspNetCore.Builder;
using NetShop.Core.Middlewares;

namespace NetShop.Core.Extensions
{
	public static class ExceptionMiddlewareExtension
	{
		public static IApplicationBuilder UseCoreException(this IApplicationBuilder app)
			=> app.UseMiddleware<ExceptionMiddleware>();
	}
}
