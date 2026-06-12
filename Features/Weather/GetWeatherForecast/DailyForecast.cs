namespace free_course.Features.Weather.GetWeatherForecast;

public sealed record DailyForecast(
    DateOnly Date,
    int MaxTemperatureC,
    int MinTemperatureC,
    WeatherCondition Condition,
    int HumidityPercent,
    int PrecipitationProbabilityPercent,
    double PrecipitationMm,
    double WindSpeedKmh,
    double UvIndex)
{
    public int MaxTemperatureF => ToFahrenheit(MaxTemperatureC);
    public int MinTemperatureF => ToFahrenheit(MinTemperatureC);

    private static int ToFahrenheit(int celsius) => (int)Math.Round(celsius * 9.0 / 5.0 + 32);
}
