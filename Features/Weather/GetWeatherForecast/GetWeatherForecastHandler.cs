using free_course.Common.Mediator;

namespace free_course.Features.Weather.GetWeatherForecast;

/// <summary>
/// Simulated forecast provider. Seeded by city and date so the same place
/// returns a stable forecast for the day, until a real weather API replaces it.
/// </summary>
public sealed class GetWeatherForecastHandler : IQueryHandler<GetWeatherForecastQuery, GetWeatherForecastResponse>
{
    private const int ForecastDays = 5;

    public async Task<GetWeatherForecastResponse> Handle(GetWeatherForecastQuery query, CancellationToken cancellationToken)
    {
        // Simulate the latency of a real weather API call.
        await Task.Delay(400, cancellationToken);

        var city = query.City.Trim();
        var today = DateOnly.FromDateTime(DateTime.Now);
        var random = new Random(HashCode.Combine(city.ToUpperInvariant(), today));

        // A per-city base temperature keeps the five days plausibly close together.
        var baseTemperatureC = random.Next(-10, 31);

        var forecasts = new List<DailyForecast>(ForecastDays);
        for (var dayOffset = 0; dayOffset < ForecastDays; dayOffset++)
        {
            var temperatureC = baseTemperatureC + random.Next(-4, 5);
            var condition = PickCondition(random, temperatureC);
            forecasts.Add(new DailyForecast(today.AddDays(dayOffset), temperatureC, condition));
        }

        return new GetWeatherForecastResponse(city, forecasts);
    }

    private static WeatherCondition PickCondition(Random random, int temperatureC)
    {
        var conditions = temperatureC <= 0
            ? [WeatherCondition.Snowy, WeatherCondition.Cloudy, WeatherCondition.PartlyCloudy, WeatherCondition.Sunny]
            : temperatureC >= 25
                ? [WeatherCondition.Sunny, WeatherCondition.Sunny, WeatherCondition.PartlyCloudy, WeatherCondition.Stormy]
                : new[] { WeatherCondition.Sunny, WeatherCondition.PartlyCloudy, WeatherCondition.Cloudy, WeatherCondition.Rainy, WeatherCondition.Stormy };

        return conditions[random.Next(conditions.Length)];
    }
}
