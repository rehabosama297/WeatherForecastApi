using System.ComponentModel.DataAnnotations;

namespace WeatherApi.DTOs;

public class RegisterRequest
{
    [Required]
    public string Username { get; set; } = default!;

    [Required, MinLength(6)]
    public string Password { get; set; } = default!;
}