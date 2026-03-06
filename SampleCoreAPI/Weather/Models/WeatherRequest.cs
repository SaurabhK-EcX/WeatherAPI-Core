namespace SampleCoreAPI.Weather.Models;

public class WeatherRequest
{
    // Easiest: send a city name. (We will geocode it.)
    public string City { get; set; } = string.Empty;

    // Optional: coordinates. If both are provided, we ignore 'city'.
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    // Optional: "metric" (default) or "imperial"
    public string? Units { get; set; } = "metric";

    // For forecast: 1–16 (default 3)
    public int Days { get; set; } = 3;
}