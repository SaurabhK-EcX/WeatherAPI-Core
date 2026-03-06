namespace SampleCoreAPI.Weather.Models;

public class CurrentWeatherResponse
{
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Units { get; set; } = "metric";

    public double Temperature { get; set; }
    public double WindSpeed { get; set; }
    public int WeatherCode { get; set; }
    public bool IsDay { get; set; }
    public DateTime TimeUtc { get; set; }
}