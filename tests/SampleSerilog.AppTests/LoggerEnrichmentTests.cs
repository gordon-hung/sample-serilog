using Microsoft.Extensions.Hosting;
using NSubstitute;
using SampleSerilog.ServiceDefaults;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace SampleSerilog.AppTests;

public class LoggerEnrichmentTests
{
	[Fact]
	public void WithServiceDefaults_Adds_App_Properties_And_Exception_Details()
	{
		var environment = Substitute.For<IHostEnvironment>();
		environment.ApplicationName.Returns("MyApp");
		environment.EnvironmentName.Returns("Staging");
		var sink = Substitute.For<ILogEventSink>();
		using var logger = new LoggerConfiguration()
			.Enrich.WithServiceDefaults(environment)
			.WriteTo.Sink(sink)
			.CreateLogger();

		logger.Error(new InvalidOperationException("boom"), "failed");

		var properties = Assert.IsType<LogEvent>(Assert.Single(sink.ReceivedCalls()).GetArguments()[0]).Properties;
		Assert.Equal("MyApp", GetValue(properties["ApplicationName"]));
		Assert.Equal("Staging", GetValue(properties["EnvironmentName"]));
		Assert.NotEqual(Guid.Empty, Assert.IsType<Guid>(GetValue(properties["RuntimeId"])));
		Assert.Contains("ApplicationStartAt", properties.Keys);
		Assert.Contains("ExceptionDetail", properties.Keys);
	}

	private static object? GetValue(LogEventPropertyValue value) => Assert.IsType<ScalarValue>(value).Value;
}
