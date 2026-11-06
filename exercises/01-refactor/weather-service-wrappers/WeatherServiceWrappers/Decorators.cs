namespace WeatherServiceWrappers;

public class ForecastCache(IWeatherService weatherService, TimeProvider time) : IWeatherService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
    private readonly Dictionary<string, (Forecast Forecast, DateTimeOffset StoredAt)> _cache = [];

    public async Task<Forecast> GetForecastAsync(string city)
    {
        Forecast forecast;
        string key = city.ToUpperInvariant();
        if (_cache.TryGetValue(key, out var entry) && time.GetUtcNow() - entry.StoredAt < CacheDuration)
        {
            forecast = entry.Forecast;
            return forecast;
        }

        forecast = await weatherService.GetForecastAsync(city);
        _cache[key] = (forecast, time.GetUtcNow());
        return forecast;
    }
}

public class ForecastInputSanitizer(IWeatherService weatherService) : IWeatherService
{
    public Task<Forecast> GetForecastAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City is required.", nameof(city));

        city = city.Trim();

        return weatherService.GetForecastAsync(city);
    }
}

public class WeatherServiceLogger(IWeatherService weatherService, IActivityLog log) : IWeatherService
{
    public async Task<Forecast> GetForecastAsync(string city)
    {
        log.Write($"GetForecast({city})");
        try
        {
            return await weatherService.GetForecastAsync(city);
        }
        catch (Exception)
        {
            log.Write($"Failed: {city}");
            throw;
        }
    }
}

public class WeatherApiLogger(IWeatherApi weatherApi, IActivityLog log, string prefix = "") : IWeatherApi
{
    public Task<Forecast> FetchForecastAsync(string city)
    {
        log.Write(prefix + city);
        return weatherApi.FetchForecastAsync(city);
    }
}