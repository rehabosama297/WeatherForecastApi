using WeatherApi.Models;

namespace WeatherApi.Repositories;

public interface IUserRepository
{
    Task<bool> ExistsAsync(string username, CancellationToken cancellation = default);
    Task AddAsync(User user, CancellationToken cancellation = default);
    Task<User?> GetAsync(string username, CancellationToken cancellation = default);
}