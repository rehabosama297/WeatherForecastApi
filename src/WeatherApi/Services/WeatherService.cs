using Microsoft.Extensions.Caching.Memory;
using WeatherApi.DTOs;

namespace WeatherApi.Services;

public class WeatherService : IWeatherService
{
    private readonly IMemoryCache _cache;
    private readonly IWeatherProvider _provider;
    private readonly MemoryCacheEntryOptions _cacheOptions;

    public WeatherService(IMemoryCache cache, IWeatherProvider provider)
    {
        _cache = cache;
        _provider = provider;
        _cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(5))
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
    }

    public async Task<WeatherResponse> GetWeatherForCityAsync(string city, CancellationToken cancellation = default)
    {
        var cacheKey = $"weather:{city.ToLowerInvariant()}";
        if (_cache.TryGetValue<WeatherResponse>(cacheKey, out var cached) && cached is not null)
        {
            return cached;
        }

        var result = await _provider.GetWeatherByCityAsync(city, cancellation);
        _cache.Set(cacheKey, result, _cacheOptions);
        return result;
    }
}