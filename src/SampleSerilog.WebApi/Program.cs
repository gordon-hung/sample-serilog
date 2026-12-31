using SampleSerilog.ServiceDefaults;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI, correlation ID and health checks shared by every sample app
builder.AddServiceDefaults();

var configuration = new ConfigurationBuilder()
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json")
	.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
	.Build();

// Learn more about configuring  Serilog at https://github.com/serilog/serilog/wiki/Configuration-Basics
// The sinks come from Serilog:WriteTo in appsettings.json
Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(configuration)
	.Enrich.WithServiceDefaults(builder.Environment)
	.Enrich.WithTraceIdentifier()
	.MinimumLevel.Debug()
	.CreateLogger();

builder.UseSerilogLogging();

// Learn more about configuring  Sentry at https://docs.sentry.io/platforms/dotnet/guides/aspnetcore/
builder.WebHost.UseSentry();

var app = builder.Build();

app.UseServiceDefaults(x => x.UseSentryTracing());

await app.RunAsync().ConfigureAwait(false);
