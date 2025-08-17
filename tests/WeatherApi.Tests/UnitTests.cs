using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;
using WeatherApi.Repositories;
using WeatherApi.Services;
using Xunit;

namespace WeatherApi.Tests;

public class UnitTests
{
    [Fact]
    public async Task Auth_Register_Then_Login_Succeeds()
    {
        var repo = new UserRepository();
        var auth = new AuthService(repo, "test_key_1234567890", "issuer", "aud", 60);

        await auth.RegisterAsync("bob", "passw0rd!");
        var login = await auth.LoginAsync("bob", "passw0rd!");

        login.Token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task WeatherService_Caches_By_City()
    {
        var memory = new MemoryCache(new MemoryCacheOptions());

        // spy provider
        int calls = 0;
        IWeatherProvider provider = new SpyProvider(() => calls++);

        var svc = new WeatherService(memory, provider);
        var w1 = await svc.GetWeatherForCityAsync("Cairo");
        var w2 = await svc.GetWeatherForCityAsync("Cairo");

        calls.Should().Be(1, "second call must be served from cache");
        w1.City.Should().Be("Cairo");
        w2.City.Should().Be("Cairo");
    }

    private class SpyProvider : IWeatherProvider
    {
        private readonly Action _onCall;
        public SpyProvider(Action onCall) => _onCall = onCall;
        public Task<WeatherApi.DTOs.WeatherResponse> GetWeatherByCityAsync(string city, System.Threading.CancellationToken cancellation = default)
        {
            _onCall();
            return new FakeWeatherProvider().GetWeatherByCityAsync(city, cancellation);
        }
    }
}