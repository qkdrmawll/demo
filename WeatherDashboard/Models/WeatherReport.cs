namespace WeatherDashboard.Models;

/// <summary>Fully resolved weather view for a location, ready for the UI.</summary>
public sealed record WeatherReport(
    string LocationName,
    string? Country,
    string? Admin1,
    string? Timezone,
    CurrentWeather Current,
    IReadOnlyList<HourlyForecast> Hourly,
    IReadOnlyList<DailyForecast> Daily);

public sealed record CurrentWeather(
    double Temperature,
    double ApparentTemperature,
    int Humidity,
    double WindSpeed,
    int WeatherCode)
{
    public WeatherCodeInfo Condition => WeatherCodes.Describe(WeatherCode);
}

public sealed record HourlyForecast(
    DateTime Time,
    double Temperature,
    int? PrecipitationProbability,
    int WeatherCode)
{
    public WeatherCodeInfo Condition => WeatherCodes.Describe(WeatherCode);
}

public sealed record DailyForecast(
    DateOnly Date,
    double TemperatureMax,
    double TemperatureMin,
    int? PrecipitationProbabilityMax,
    int WeatherCode)
{
    public WeatherCodeInfo Condition => WeatherCodes.Describe(WeatherCode);
}
