using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WeatherApi.DTOs;
using WeatherApi.Models;
using WeatherApi.Repositories;

namespace WeatherApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly string _jwtKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryMinutes;

    public AuthService(IUserRepository repo, string jwtKey, string issuer, string audience, int expiryMinutes)
    {
        _repo = repo;
        _jwtKey = jwtKey;
        _issuer = issuer;
        _audience = audience;
        _expiryMinutes = expiryMinutes;
    }

    public async Task RegisterAsync(string username, string password, CancellationToken cancellation = default)
    {
        if (await _repo.ExistsAsync(username, cancellation))
            throw new InvalidOperationException("User already exists");

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        byte[] hash = deriveBytes.GetBytes(32);

        var user = new User
        {
            Username = username,
            PasswordHash = hash,
            Salt = salt
        };
        await _repo.AddAsync(user, cancellation);
    }

    public async Task<LoginResponse> LoginAsync(string username, string password, CancellationToken cancellation = default)
    {
        var user = await _repo.GetAsync(username, cancellation);
        if (user is null) throw new UnauthorizedAccessException("Invalid credentials");

        using var deriveBytes = new Rfc2898DeriveBytes(password, user.Salt, 100_000, HashAlgorithmName.SHA256);
        byte[] hash = deriveBytes.GetBytes(32);

        if (!CryptographicOperations.FixedTimeEquals(hash, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        var handler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_expiryMinutes);

        var claims = new List<Claim>{
            new Claim(ClaimTypes.Name, username)
        };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new LoginResponse { Token = handler.WriteToken(token), ExpiresAt = expires };
    }
}