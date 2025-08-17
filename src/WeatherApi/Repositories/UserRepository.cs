using System.Collections.Concurrent;
using WeatherApi.Models;

namespace WeatherApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public Task<bool> ExistsAsync(string username, CancellationToken cancellation = default)
        => Task.FromResult(_users.ContainsKey(username));

    public Task AddAsync(User user, CancellationToken cancellation = default)
    {
        if (!_users.TryAdd(user.Username, user))
            throw new InvalidOperationException("User already exists");
        return Task.CompletedTask;
    }

    public Task<User?> GetAsync(string username, CancellationToken cancellation = default)
    {
        _users.TryGetValue(username, out var user);
        return Task.FromResult(user);
    }
}