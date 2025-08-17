using WeatherApi.Models;

namespace WeatherApi.DTOs;

public class WeatherResponse
{
    public string City { get; set; } = default!;
    public IEnumerable<WeatherForecast> Forecasts { get; set; } = Enumerable.Empty<WeatherForecast>();
}