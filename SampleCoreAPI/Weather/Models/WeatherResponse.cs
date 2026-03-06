namespace SampleCoreAPI.Models;

public class WeatherResponse
{
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public string Conditions { get; set; } = string.Empty;
}
