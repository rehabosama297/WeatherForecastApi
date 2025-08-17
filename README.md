# Weather Forecast API (Pre-Interview Task)

A minimal ASP.NET Core Web API (.NET 8) that demonstrates:

- JWT-based authentication (no Identity)
- Authenticated weather endpoint
- Clean-ish separation with Repository/Service pattern
- In-memory caching for performance
- Unit & integration tests (xUnit)

## Endpoints

| Method | URL                 | Description            |
|-------|---------------------|------------------------|
| POST  | `/api/auth/register`| Register new user      |
| POST  | `/api/auth/login`   | Authenticate user      |
| GET   | `/api/weather?city=xx` | Get city weather (auth) |

## Quick Start

Requirements: .NET SDK 8.0+

```bash
git clone <your-fork-or-repo>
cd WeatherForecastApi/src/WeatherApi
dotnet restore
dotnet run
```

Browse Swagger at `https://localhost:5001/swagger` (or the shown URL).

### Typical Flow

1. Register  
   `POST /api/auth/register`  
   Body:
   ```json
   { "username": "alice", "password": "password123" }
   ```

2. Login  
   `POST /api/auth/login`  
   Response contains:
   ```json
   { "token": "<JWT>", "expiresAt": "..." }
   ```

3. Call Weather  
   `GET /api/weather?city=Cairo` with header:
   ```
   Authorization: Bearer <JWT>
   ```

## Implementation Notes

- **Auth**: PBKDF2 (Rfc2898DeriveBytes) with per-user salt. JWT via `Microsoft.AspNetCore.Authentication.JwtBearer`.
- **Storage**: In-memory `ConcurrentDictionary` user repository.
- **Weather**: `FakeWeatherProvider` returns deterministic pseudo-random 5‑day forecast.
- **Caching**: `IMemoryCache` with sliding 5m / absolute 30m.
- **Testability**: Everything behind interfaces and injected.

## Tests

From repo root:

```bash
dotnet test
```

Includes:
- **Unit**: AuthService and WeatherService (caching behavior).
- **Integration**: Full register → login → authorized `/api/weather` via TestServer.

## Configuration

`src/WeatherApi/appsettings.json`

```json
{
  "Jwt": {
    "Issuer": "WeatherApi",
    "Audience": "WeatherApiAudience",
    "Key": "super_secret_development_key_12345",
    "ExpiresMinutes": 60
  }
}
```

> ⚠️ For production, put `Jwt:Key` in secure configuration and rotate regularly.

## Folder Structure

```
src/WeatherApi
  Controllers/
  DTOs/
  Models/
  Repositories/
  Services/
tests/WeatherApi.Tests
```

---

**Authoring tip**: Feel free to rename namespaces or move files to fit your preferred clean architecture style (e.g., split into Domain/Application/Infrastructure).