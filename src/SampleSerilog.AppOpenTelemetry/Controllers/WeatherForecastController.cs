using Microsoft.AspNetCore.Mvc;
using SampleSerilog.ServiceDefaults;

namespace SampleSerilog.AppOpenTelemetry.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
	[HttpGet(Name = "GetWeatherForecast")]
	public IEnumerable<WeatherForecast> Get() => WeatherForecast.CreateNextFiveDays();
}
