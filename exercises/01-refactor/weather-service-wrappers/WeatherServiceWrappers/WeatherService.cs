namespace WeatherServiceWrappers;

// The actual business logic here is ONE line: ask the API for a forecast.
// Everything else is logging, validation, caching and error handling,
// and the next service we write will need exactly the same thing...
public class WeatherService(IWeatherApi api) : IWeatherService
{
    public async Task<Forecast> GetForecastAsync(string city)
    {
        return await api.FetchForecastAsync(city);
    }
}
