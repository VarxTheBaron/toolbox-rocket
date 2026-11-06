namespace WeatherServiceWrappers;

/// <summary>
/// The composition root. The tests create the weather service ONLY through this method,
/// so you may change how it is built (for example: wrap it in decorators) as much as you like.
/// </summary>
public static class Composition
{
    public static IWeatherService CreateWeatherService(IWeatherApi api, IActivityLog log, TimeProvider time)
    {
        api = new WeatherApiLogger(api, log, "API call: ");

        IWeatherService weatherService = new WeatherService(api);
        weatherService = new ForecastCache(weatherService, time);
        weatherService = new WeatherServiceLogger(weatherService, log);
        weatherService = new ForecastInputSanitizer(weatherService);

        return weatherService;
    }
}
