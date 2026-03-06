namespace SampleCoreAPI.Weather.Models;

public class ForecastDay
{
    public DateTime Date { get; set; }
    public double TempMin { get; set; }
    public double TempMax { get; set; }
}

public class ForecastResponse
{
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Units { get; set; } = "metric";
    public List<ForecastDay> Days { get; set; } = new();
}