using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NetShop.Core.Abstractions.Localization;
using NetShop.Core.Abstractions.Logging;
using NetShop.Core.Exceptions;
using System.Text.Json;

namespace NetShop.Core.Middlewares
{
	public sealed class ExceptionMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly IAppLogger<ExceptionMiddleware> _logger;
		public ExceptionMiddleware(RequestDelegate next, IAppLogger<ExceptionMiddleware> logger)
			=> (_next, _logger) = (next, logger);

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (FluentValidation.ValidationException ex)
			{
				_logger.Error(ex, "Validation exception");

				context.Response.StatusCode = StatusCodes.Status400BadRequest;
				context.Response.ContentType = "application/json";

				var localizer = context.RequestServices.GetRequiredService<ILocalizer>();

				var errors = ex.Errors
					.GroupBy(e => e.PropertyName)
					.ToDictionary(
						g => g.Key,
						g => g.Select(x =>
							localizer[x.ErrorMessage] ?? x.ErrorMessage
						).Distinct().ToArray()
					);

				var problemDetails = new
				{
					title = localizer["Validation:Failed"] ?? "Validation failed",
					status = 400,
					errors
				};

				await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
			}
			catch (BusinessException ex)
			{
				_logger.Error(ex, "Business exception");
				context.Response.StatusCode = StatusCodes.Status400BadRequest;
				context.Response.ContentType = "application/json";

				var payload = new
				{
					title = "Business error",
					status = 400,
					errors = new Dictionary<string, string[]>
					{
						{ string.Empty, new[] { ex.Message } }
					}
				};

				await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
			}

			catch (NotFoundException ex)
			{
				_logger.Error(ex, "Not found exception");
				context.Response.StatusCode = StatusCodes.Status404NotFound;
				context.Response.ContentType = "application/json";

				var payload = new
				{
					title = "Not found",
					status = 404,
					errors = new Dictionary<string, string[]>
					{
						{ string.Empty, new[] { ex.Message } }
					}
				};

				await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
			}

			catch (UnauthorizedAccessException ex)
			{
				_logger.Error(ex, "Unauthorized exception");
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				context.Response.ContentType = "application/json";

				var payload = new
				{
					title = "Unauthorized",
					status = 401,
					errors = new Dictionary<string, string[]>
					{
						{ string.Empty, new[] { "Unauthorized error" } }
					}
				};

				await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
			}

			catch (Exception ex)
			{
				_logger.Error(ex, "Unhandled exception");
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				context.Response.ContentType = "application/json";

				var payload = new
				{
					title = "Server error",
					status = 500,
					errors = new Dictionary<string, string[]>
					{
						{ string.Empty, new[] { "Unexpected error" } }
					}
				};

				await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
			}

		}
	}
}
