using Microsoft.AspNetCore.Mvc;
using SampleCoreAPI.Models;
using SampleCoreAPI.Weather;
using SampleCoreAPI.Weather.Models;

namespace SampleCoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _service;

    public WeatherController(IWeatherService service)
    {
        _service = service;
    }

    /// <summary>
    /// Current weather. Send either 'city' or both 'latitude' and 'longitude'.
    /// </summary>
    [HttpPost("current")]
    public async Task<IActionResult> Current([FromBody] WeatherRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.City) &&
            (request.Latitude is null || request.Longitude is null))
        {
            return ValidationProblem("Send either 'city' or both 'latitude' and 'longitude'.");
        }

        var result = await _service.GetCurrentAsync(request, ct);
        return result is null ? NotFound(new { message = "Weather not found." }) : Ok(result);
    }

    /// <summary>
    /// Daily forecast. 'days' defaults to 3, allowed 1–16.
    /// </summary>
    [HttpPost("forecast")]
    public async Task<IActionResult> Forecast([FromBody] WeatherRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.City) &&
            (request.Latitude is null || request.Longitude is null))
        {
            return ValidationProblem("Send either 'city' or both 'latitude' and 'longitude'.");
        }

        var result = await _service.GetForecastAsync(request, ct);
        return result is null ? NotFound(new { message = "Forecast not found." }) : Ok(result);
    }
}
