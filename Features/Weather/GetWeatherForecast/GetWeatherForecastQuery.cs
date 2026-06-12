using free_course.Common.Mediator;

namespace free_course.Features.Weather.GetWeatherForecast;

public sealed record GetWeatherForecastQuery(string City) : IQuery<GetWeatherForecastResponse>;
