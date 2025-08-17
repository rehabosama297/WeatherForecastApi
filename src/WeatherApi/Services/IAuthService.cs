using WeatherApi.DTOs;

namespace WeatherApi.Services;

public interface IAuthService
{
    Task RegisterAsync(string username, string password, CancellationToken cancellation = default);
    Task<LoginResponse> LoginAsync(string username, string password, CancellationToken cancellation = default);
}