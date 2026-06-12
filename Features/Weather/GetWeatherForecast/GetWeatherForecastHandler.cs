using free_course.Common.Mediator;

namespace free_course.Features.Weather.GetWeatherForecast;

/// <summary>
/// Fetches a real forecast from Open-Meteo: first geocodes the place name,
/// then requests the daily forecast for the resolved coordinates.
/// </summary>
public sealed class GetWeatherForecastHandler(OpenMeteoClient openMeteo)
    : IQueryHandler<GetWeatherForecastQuery, GetWeatherForecastResponse>
{
    private const int ForecastDays = 5;

    public async Task<GetWeatherForecastResponse> Handle(GetWeatherForecastQuery query, CancellationToken cancellationToken)
    {
        var city = query.City.Trim();

        var place = await openMeteo.FindPlaceAsync(city, cancellationToken);
        if (place is null)
        {
            // Unknown place: an empty forecast list lets the UI show a "not found" message.
            return new GetWeatherForecastResponse(city, []);
        }

        var daily = await openMeteo.GetDailyForecastAsync(place, ForecastDays, cancellationToken);

        var forecasts = new List<DailyForecast>(daily.Dates.Count);
        for (var i = 0; i < daily.Dates.Count; i++)
        {
            forecasts.Add(new DailyForecast(
                daily.Dates[i],
                (int)Math.Round(daily.MaxTemperaturesC[i]),
                (int)Math.Round(daily.MinTemperaturesC[i]),
                MapCondition(daily.WeatherCodes[i]),
                daily.MeanHumiditiesPercent[i] ?? 0,
                daily.PrecipitationProbabilitiesPercent[i] ?? 0,
                daily.PrecipitationSumsMm[i] ?? 0,
                daily.MaxWindSpeedsKmh[i] ?? 0,
                daily.MaxUvIndices[i] ?? 0));
        }

        return new GetWeatherForecastResponse(place.DisplayName, forecasts);
    }

    /// <summary>Maps WMO weather interpretation codes to our condition enum.</summary>
    private static WeatherCondition MapCondition(int wmoCode) => wmoCode switch
    {
        0 => WeatherCondition.Sunny,
        1 or 2 => WeatherCondition.PartlyCloudy,
        3 or 45 or 48 => WeatherCondition.Cloudy,
        >= 51 and <= 67 => WeatherCondition.Rainy,
        >= 71 and <= 77 => WeatherCondition.Snowy,
        80 or 81 or 82 => WeatherCondition.Rainy,
        85 or 86 => WeatherCondition.Snowy,
        >= 95 => WeatherCondition.Stormy,
        _ => WeatherCondition.Cloudy
    };
}
