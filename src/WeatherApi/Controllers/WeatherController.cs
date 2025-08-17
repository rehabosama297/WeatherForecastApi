using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _service;

    public WeatherController(IWeatherService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get([FromQuery] string city, CancellationToken cancellation)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest(new { error = "city is required" });

        var resp = await _service.GetWeatherForCityAsync(city, cancellation);
        return Ok(resp);
    }
}