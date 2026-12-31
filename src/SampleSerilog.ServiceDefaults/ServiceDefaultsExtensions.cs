using System.Net.Mime;
using System.Text.Json.Serialization;
using CorrelationId;
using CorrelationId.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SampleSerilog.ServiceDefaults.Correlations;
using SampleSerilog.ServiceDefaults.Filters;
using Scalar.AspNetCore;
using Serilog;

namespace SampleSerilog.ServiceDefaults;

/// <summary>
/// Web API plumbing shared by every sample app. The Serilog setup itself stays in the Program.cs of each app.
/// </summary>
public static class ServiceDefaultsExtensions
{
	/// <summary>
	/// Adds controllers, OpenAPI, correlation ID and health checks.
	/// </summary>
	public static WebApplicationBuilder AddServiceDefaults(this WebApplicationBuilder builder)
	{
		builder.Services
			.AddRouting(options => options.LowercaseUrls = true)
			.AddControllers(options =>
			{
				options.Filters.Add(new ProducesAttribute(MediaTypeNames.Application.Json));
				options.Filters.Add(new ConsumesAttribute(MediaTypeNames.Application.Json));
				options.Filters.Add<HandleCorrelationActionFilter>();
			})
			.AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		builder.Services.AddOpenApi();

		//Learn more about configuring CorrelationId at https://github.com/stevejgordon/CorrelationId/wiki
		builder.Services.AddCorrelationId<CustomCorrelationIdProvider>(options =>
		{
			options.AddToLoggingScope = true;
			options.LoggingScopeKey = CorrelationIdOptions.DefaultHeader;
		});

		//Learn more about configuring HealthChecks at https://learn.microsoft.com/zh-tw/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-9.0
		builder.Services.AddHealthChecks()
			.AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);

		return builder;
	}

	/// <summary>
	/// Sends every log to <see cref="Log.Logger"/> instead of the default providers. Call it after setting the logger.
	/// </summary>
	public static WebApplicationBuilder UseSerilogLogging(this WebApplicationBuilder builder)
	{
		builder.Logging.ClearProviders().AddSerilog();

		builder.Host.UseSerilog();

		return builder;
	}

	/// <summary>
	/// Configures the HTTP request pipeline.
	/// </summary>
	/// <param name="app">The application.</param>
	/// <param name="configureBeforeAuthorization">Adds middleware between the Serilog request logging and the authorization.</param>
	public static WebApplication UseServiceDefaults(this WebApplication app, Action<WebApplication>? configureBeforeAuthorization = null)
	{
		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();
			app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1"));// swagger/
			app.UseReDoc(options => options.SpecUrl("/openapi/v1.json"));//api-docs/
			app.MapScalarApiReference();//scalar/v1
		}

		app.UseHttpsRedirection();

		app.UseSerilogRequestLogging();

		configureBeforeAuthorization?.Invoke(app);

		app.UseAuthorization();

		app.MapControllers();

		app.UseHealthChecks("/live", CreateHealthCheckOptions(check => check.Tags.Contains("live")));
		app.UseHealthChecks("/healthz", CreateHealthCheckOptions(_ => true));

		return app;
	}

	private static HealthCheckOptions CreateHealthCheckOptions(Func<HealthCheckRegistration, bool> predicate)
		=> new()
		{
			Predicate = predicate,
			ResultStatusCodes =
			{
				[HealthStatus.Healthy] = StatusCodes.Status200OK,
				[HealthStatus.Degraded] = StatusCodes.Status200OK,
				[HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
			}
		};
}
