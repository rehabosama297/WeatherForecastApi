using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using WeatherApi.DTOs;
using Xunit;

namespace WeatherApi.Tests;

public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public IntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task FullFlow_Register_Login_Weather()
    {
        var client = _factory.CreateClient();

        // Register
        var reg = await client.PostAsJsonAsync("/api/auth/register", new { username = "alice", password = "secret123" });
        reg.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        // Login
        var loginResp = await client.PostAsJsonAsync("/api/auth/login", new { username = "alice", password = "secret123" });
        loginResp.EnsureSuccessStatusCode();
        var login = await loginResp.Content.ReadFromJsonAsync<LoginResponse>();
        login.Should().NotBeNull();
        login!.Token.Should().NotBeNullOrWhiteSpace();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);

        // Weather
        var weatherResp = await client.GetAsync("/api/weather?city=Alexandria");
        weatherResp.EnsureSuccessStatusCode();
        var body = await weatherResp.Content.ReadAsStringAsync();
        body.Should().Contain("Alexandria");
    }
}