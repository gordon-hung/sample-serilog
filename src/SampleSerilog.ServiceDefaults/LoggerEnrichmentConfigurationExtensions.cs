using CorrelationId;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Configuration;
using Serilog.Exceptions;

namespace SampleSerilog.ServiceDefaults;

public static class LoggerEnrichmentConfigurationExtensions
{
	/// <summary>
	/// Adds the enrichers used by every sample app: exception details, application, environment, run and correlation ID.
	/// </summary>
	public static LoggerConfiguration WithServiceDefaults(this LoggerEnrichmentConfiguration enrich, IHostEnvironment environment)
		=> enrich.WithExceptionDetails()
			.Enrich.WithProperty("ApplicationName", environment.ApplicationName)
			.Enrich.WithProperty("EnvironmentName", environment.EnvironmentName)
			.Enrich.WithProperty("RuntimeId", SequentialGuid.GuidV7.NewGuid())
			.Enrich.WithProperty("ApplicationStartAt", DateTimeOffset.UtcNow.ToString("u"))
			.Enrich.WithCorrelationIdHeader(CorrelationIdOptions.DefaultHeader);
}
