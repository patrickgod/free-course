namespace free_course.Features.Weather.GetWeatherForecast;

public sealed record GetWeatherForecastResponse(string City, IReadOnlyList<DailyForecast> Forecasts);
