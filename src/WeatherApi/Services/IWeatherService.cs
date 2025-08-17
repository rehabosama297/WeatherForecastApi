using WeatherApi.DTOs;

namespace WeatherApi.Services;

public interface IWeatherService
{
    Task<WeatherResponse> GetWeatherForCityAsync(string city, CancellationToken cancellation = default);
}

public interface IWeatherProvider
{
    Task<WeatherResponse> GetWeatherByCityAsync(string city, CancellationToken cancellation = default);
}