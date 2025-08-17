using WeatherApi.DTOs;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class FakeWeatherProvider : IWeatherProvider
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public Task<WeatherResponse> GetWeatherByCityAsync(string city, CancellationToken cancellation = default)
    {
        var seed = city.ToLowerInvariant().GetHashCode();
        var rand = new Random(seed);

        var forecasts = Enumerable.Range(1, 5).Select(i => new WeatherForecast
        {
            City = city,
            Date = DateTime.UtcNow.Date.AddDays(i),
            TemperatureC = rand.Next(-5, 40),
            Summary = Summaries[rand.Next(Summaries.Length)]
        }).ToArray();

        return Task.FromResult(new WeatherResponse
        {
            City = city,
            Forecasts = forecasts
        });
    }
}