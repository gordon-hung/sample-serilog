using SampleSerilog.ServiceDefaults;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Controllers, OpenAPI, correlation ID and health checks shared by every sample app
builder.AddServiceDefaults();

// Learn more about configuring  Serilog at https://github.com/serilog/serilog/wiki/Configuration-Basics
// The sinks come from Serilog:WriteTo in appsettings.json
Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(builder.Configuration)
	.Enrich.WithServiceDefaults(builder.Environment)
	.MinimumLevel.Debug()
	.CreateLogger();

builder.UseSerilogLogging();

var app = builder.Build();

app.UseServiceDefaults();

await app.RunAsync().ConfigureAwait(false);
