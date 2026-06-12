using System.Globalization;
using System.Text.Json.Serialization;

namespace free_course.Features.Weather.GetWeatherForecast;

/// <summary>
/// Thin client for the free Open-Meteo APIs (https://open-meteo.com).
/// No API key required; free for non-commercial use.
/// </summary>
public sealed class OpenMeteoClient(HttpClient httpClient)
{
    public async Task<GeocodedPlace?> FindPlaceAsync(string name, CancellationToken cancellationToken)
    {
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(name)}&count=1&language=en&format=json";
        var response = await httpClient.GetFromJsonAsync<GeocodingResponse>(url, cancellationToken);
        return response?.Results is [var place, ..] ? place : null;
    }

    public async Task<DailyWeather> GetDailyForecastAsync(GeocodedPlace place, int days, CancellationToken cancellationToken)
    {
        const string dailyVariables = "weather_code,temperature_2m_max,temperature_2m_min,relative_humidity_2m_mean,precipitation_probability_max,precipitation_sum,wind_speed_10m_max,uv_index_max";
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.open-meteo.com/v1/forecast?latitude={place.Latitude}&longitude={place.Longitude}&daily={dailyVariables}&forecast_days={days}&timezone=auto");
        var response = await httpClient.GetFromJsonAsync<ForecastResponse>(url, cancellationToken);
        return response?.Daily ?? throw new InvalidOperationException("Open-Meteo returned an empty forecast response.");
    }

    private sealed record GeocodingResponse(
        [property: JsonPropertyName("results")] IReadOnlyList<GeocodedPlace>? Results);

    private sealed record ForecastResponse(
        [property: JsonPropertyName("daily")] DailyWeather? Daily);
}

public sealed record GeocodedPlace(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("country")] string? Country)
{
    public string DisplayName => string.IsNullOrWhiteSpace(Country) ? Name : $"{Name}, {Country}";
}

// Numeric series are nullable: Open-Meteo returns null entries for places
// where a variable has no coverage (e.g. precipitation probability).
public sealed record DailyWeather(
    [property: JsonPropertyName("time")] IReadOnlyList<DateOnly> Dates,
    [property: JsonPropertyName("weather_code")] IReadOnlyList<int> WeatherCodes,
    [property: JsonPropertyName("temperature_2m_max")] IReadOnlyList<double> MaxTemperaturesC,
    [property: JsonPropertyName("temperature_2m_min")] IReadOnlyList<double> MinTemperaturesC,
    [property: JsonPropertyName("relative_humidity_2m_mean")] IReadOnlyList<int?> MeanHumiditiesPercent,
    [property: JsonPropertyName("precipitation_probability_max")] IReadOnlyList<int?> PrecipitationProbabilitiesPercent,
    [property: JsonPropertyName("precipitation_sum")] IReadOnlyList<double?> PrecipitationSumsMm,
    [property: JsonPropertyName("wind_speed_10m_max")] IReadOnlyList<double?> MaxWindSpeedsKmh,
    [property: JsonPropertyName("uv_index_max")] IReadOnlyList<double?> MaxUvIndices);
