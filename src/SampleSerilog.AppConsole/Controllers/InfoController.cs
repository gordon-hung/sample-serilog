using Microsoft.AspNetCore.Mvc;
using SampleSerilog.ServiceDefaults.Controllers;

namespace SampleSerilog.AppConsole.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : InfoControllerBase;
