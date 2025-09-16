using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetShop.Core.Abstractions.Localization;
using NetShop.Infrastructure.Localization;
using System.Globalization;

namespace NetShop.Application.Configurations
{
	public static class LocalizationConfig
	{
		public static IServiceCollection AddAppLocalization(this IServiceCollection services)
		{
			services.AddScoped<ILocalizer>(sp =>
			{
				var env = sp.GetRequiredService<IHostEnvironment>();
				var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
				return new JsonLocalizer(env, culture);
			});

			return services;
		}

		public static IApplicationBuilder UseAppLocalization(this IApplicationBuilder app)
		{
			var supported = new[] { "en-US", "tr-TR" };
			var opts = new RequestLocalizationOptions()
				.SetDefaultCulture("en-US")
				.AddSupportedCultures(supported)
				.AddSupportedUICultures(supported);

			app.UseRequestLocalization(opts);
			return app;
		}
	}
}
