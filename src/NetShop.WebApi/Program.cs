using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using NetShop.Application.Configurations;
using NetShop.Core.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var requireAuthorizePolicy = new AuthorizationPolicyBuilder()
	.RequireAuthenticatedUser()
	.Build();

builder.Host.UseSerilog((ctx, cfg) =>
	cfg.ReadFrom.Configuration(ctx.Configuration)
	   .Enrich.FromLogContext()
	   .WriteTo.Console()
	   .WriteTo.File(
		path: "Logs/log-.txt",        // günlük klasör
		rollingInterval: RollingInterval.Day, // her gün yeni dosya
		retainedFileCountLimit: 10,   // en fazla 10 dosya
		fileSizeLimitBytes: 10_000_000, // 10 MB
		rollOnFileSizeLimit: true,
		shared: true
	));

builder.Services.AddControllers(opt =>
{
	opt.Filters.Add(new AuthorizeFilter(requireAuthorizePolicy));
});

builder.Services
	.AddApplicationServices(builder.Configuration)
	.AddAppLocalization();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseCoreException();
app.UseSerilogRequestLogging();
app.UseAppLocalization();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
