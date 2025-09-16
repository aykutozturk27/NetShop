using Asp.Versioning;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using NetShop.Application.Services.Security;
using NetShop.Core.Abstractions.Caching;
using NetShop.Core.Abstractions.Localization;
using NetShop.Core.Abstractions.Logging;
using NetShop.Core.Abstractions.Repositories;
using NetShop.Core.Pipelines.Validation;
using NetShop.Core.Security;
using NetShop.Domain.Entities;
using NetShop.Infrastructure.Caching;
using NetShop.Infrastructure.Localization;
using NetShop.Infrastructure.Logging;
using NetShop.Infrastructure.Persistence;
using NetShop.Infrastructure.Repositories;
using System.Reflection;
using System.Text;

namespace NetShop.Application.Configurations
{
	public static class ApplicationServiceRegistration
	{
		public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
		{
			// DbContext (SQL Server)
			services.AddDbContext<AppDbContext>(o => o.UseSqlServer(configuration.GetConnectionString("SqlServer")));

			// Redis
			services.AddStackExchangeRedisCache(o => o.Configuration = configuration.GetConnectionString("Redis"));

			// DI bindings
			services.AddSingleton(typeof(IAppLogger<>), typeof(SerilogAppLogger<>));
			services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));
			services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped<ICacheService, RedisCacheService>();
			services.AddScoped<ILocalizer, JsonLocalizer>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

			// MediatR / AutoMapper / FluentValidation
			services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

			services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
			services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));

			// JWT config (Core options)
			services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
			var jwt = configuration.GetSection("Jwt").Get<JwtOptions>()!;
			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
				.AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = jwt.Issuer,
					ValidAudience = jwt.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey))
				});
			services.AddAuthorization(o => o.AddPolicy("AdminOnly", p => p.RequireRole("Admin")));

			// API Versioning
			services.AddApiVersioning(opt =>
			{
				opt.DefaultApiVersion = new ApiVersion(1, 0);
				opt.AssumeDefaultVersionWhenUnspecified = true;
				opt.ReportApiVersions = true;
			});

			// Swagger
			services.AddEndpointsApiExplorer();
			services.AddSwaggerGen();

			// HealthChecks
			services.AddHealthChecks()
				.AddSqlServer(configuration.GetConnectionString("SqlServer")!,
							  failureStatus: HealthStatus.Degraded, 
							  name: "sql")
				.AddRedis(configuration.GetConnectionString("Redis")!,
						  failureStatus: HealthStatus.Degraded, 
						  name: "redis");

			services.AddHttpContextAccessor();
			return services;
		}
	}
}
