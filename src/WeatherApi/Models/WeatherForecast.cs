namespace WeatherApi.Models;

public class WeatherForecast
{
    public string City { get; set; } = default!;
    public DateTime Date { get; set; }
    public int TemperatureC { get; set; }
    public string Summary { get; set; } = default!;

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}