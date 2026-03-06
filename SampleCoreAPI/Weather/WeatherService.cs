using SampleCoreAPI.Weather.Models;
using System.Globalization;
using System.Net.Http.Json;

namespace SampleCoreAPI.Weather;

public interface IWeatherService
{
    Task<CurrentWeatherResponse?> GetCurrentAsync(WeatherRequest req, CancellationToken ct);
    Task<ForecastResponse?> GetForecastAsync(WeatherRequest req, CancellationToken ct);
}

public class WeatherService : IWeatherService
{
    private readonly IHttpClientFactory _httpFactory;

    public WeatherService(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public async Task<CurrentWeatherResponse?> GetCurrentAsync(WeatherRequest req, CancellationToken ct)
    {
        var (lat, lon, label) = await ResolveLocationAsync(req, ct);
        if (lat is null || lon is null) return null;

        var (tempUnit, windUnit, uiUnits) = UnitsToOpenMeteo(req.Units);

        string url =
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat.Value.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={lon.Value.ToString(CultureInfo.InvariantCulture)}" +
            $"&current_weather=true" +
            $"&temperature_unit={tempUnit}" +
            $"&windspeed_unit={windUnit}" +
            $"&timezone=UTC";

        var http = _httpFactory.CreateClient();
        using var res = await http.GetAsync(url, ct);
        if (!res.IsSuccessStatusCode) return null;

        var data = await res.Content.ReadFromJsonAsync<OpenMeteoForecastDto>(cancellationToken: ct);
        if (data?.current_weather is null) return null;

        var c = data.current_weather;
        return new CurrentWeatherResponse
        {
            Location = label,
            Latitude = data.latitude,
            Longitude = data.longitude,
            Units = uiUnits,
            Temperature = c.temperature,
            WindSpeed = c.windspeed,
            WeatherCode = c.weathercode,
            IsDay = c.is_day == 1,
            TimeUtc = DateTime.Parse(c.time, null, DateTimeStyles.AdjustToUniversal)
        };
    }

    public async Task<ForecastResponse?> GetForecastAsync(WeatherRequest req, CancellationToken ct)
    {
        var (lat, lon, label) = await ResolveLocationAsync(req, ct);
        if (lat is null || lon is null) return null;

        int days = Math.Clamp(req.Days <= 0 ? 3 : req.Days, 1, 16);
        var (tempUnit, windUnit, uiUnits) = UnitsToOpenMeteo(req.Units);

        string url =
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat.Value.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={lon.Value.ToString(CultureInfo.InvariantCulture)}" +
            $"&daily=temperature_2m_max,temperature_2m_min" +
            $"&forecast_days={days}" +
            $"&temperature_unit={tempUnit}" +
            $"&windspeed_unit={windUnit}" +
            $"&timezone=UTC";

        var http = _httpFactory.CreateClient();
        using var res = await http.GetAsync(url, ct);
        if (!res.IsSuccessStatusCode) return null;

        var data = await res.Content.ReadFromJsonAsync<OpenMeteoForecastDto>(cancellationToken: ct);
        if (data?.daily?.time == null) return null;

        var resp = new ForecastResponse
        {
            Location = label,
            Latitude = data.latitude,
            Longitude = data.longitude,
            Units = uiUnits
        };

        for (int i = 0; i < data.daily.time.Count; i++)
        {
            resp.Days.Add(new ForecastDay
            {
                Date = DateTime.Parse(data.daily.time[i]).Date,
                TempMin = data.daily.temperature_2m_min[i],
                TempMax = data.daily.temperature_2m_max[i]
            });
        }

        return resp;
    }

    // ---------------- helpers ----------------

    private async Task<(double? lat, double? lon, string label)> ResolveLocationAsync(
        WeatherRequest req, CancellationToken ct)
    {
        // Use provided coordinates if present
        if (req.Latitude is double lat && req.Longitude is double lon)
            return (lat, lon, $"{lat},{lon}");

        // Else geocode the city via Open-Meteo (no API key required)
        if (!string.IsNullOrWhiteSpace(req.City))
        {
            string name = Uri.EscapeDataString(req.City);
            string geocodeUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={name}&count=1";

            var http = _httpFactory.CreateClient();
            using var res = await http.GetAsync(geocodeUrl, ct);
            if (!res.IsSuccessStatusCode) return (null, null, "");

            var geo = await res.Content.ReadFromJsonAsync<OpenMeteoGeocodingDto>(cancellationToken: ct);
            var first = geo?.results?.FirstOrDefault();
            if (first is null) return (null, null, "");

            string label = string.IsNullOrWhiteSpace(first.country) ? first.name : $"{first.name}, {first.country}";
            return (first.latitude, first.longitude, label);
        }

        return (null, null, "");
    }

    private static (string tempUnit, string windUnit, string uiUnits) UnitsToOpenMeteo(string? units)
    {
        // Open-Meteo expects temperature_unit=[celsius|fahrenheit], windspeed_unit=[kmh|ms|mph|kn]
        if (string.Equals(units, "imperial", StringComparison.OrdinalIgnoreCase))
            return ("fahrenheit", "mph", "imperial");

        // default to metric
        return ("celsius", "kmh", "metric");
    }

    // -------- minimal DTOs for Open‑Meteo responses (internal) --------

    private class OpenMeteoGeocodingDto
    {
        public List<GeoResult>? results { get; set; }

        public class GeoResult
        {
            public string name { get; set; } = "";
            public string? country { get; set; }
            public double latitude { get; set; }
            public double longitude { get; set; }
        }
    }

    private class OpenMeteoForecastDto
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public CurrentWeather? current_weather { get; set; }
        public Daily? daily { get; set; }

        public class CurrentWeather
        {
            public double temperature { get; set; }
            public double windspeed { get; set; }
            public int weathercode { get; set; }
            public int is_day { get; set; } // 1 day, 0 night
            public string time { get; set; } = "";
        }

        public class Daily
        {
            public List<string> time { get; set; } = new();
            public List<double> temperature_2m_max { get; set; } = new();
            public List<double> temperature_2m_min { get; set; } = new();
        }
    }
}
