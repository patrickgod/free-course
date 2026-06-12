namespace free_course.Features.Weather.GetWeatherForecast;

public sealed record DailyForecast(DateOnly Date, int TemperatureC, WeatherCondition Condition)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
