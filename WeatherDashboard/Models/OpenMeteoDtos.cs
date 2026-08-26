using System.Text.Json.Serialization;

namespace WeatherDashboard.Models;

// ---- Geocoding API DTOs ----

public sealed record GeocodingResponse(
    [property: JsonPropertyName("results")] IReadOnlyList<GeocodingResult>? Results);

public sealed record GeocodingResult(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("admin1")] string? Admin1,
    [property: JsonPropertyName("timezone")] string? Timezone);

// ---- Forecast API DTOs ----

public sealed record ForecastResponse(
    [property: JsonPropertyName("timezone")] string? Timezone,
    [property: JsonPropertyName("current")] CurrentBlock? Current,
    [property: JsonPropertyName("hourly")] HourlyBlock? Hourly,
    [property: JsonPropertyName("daily")] DailyBlock? Daily);

public sealed record CurrentBlock(
    [property: JsonPropertyName("time")] string? Time,
    [property: JsonPropertyName("temperature_2m")] double Temperature2m,
    [property: JsonPropertyName("apparent_temperature")] double ApparentTemperature,
    [property: JsonPropertyName("relative_humidity_2m")] int RelativeHumidity2m,
    [property: JsonPropertyName("wind_speed_10m")] double WindSpeed10m,
    [property: JsonPropertyName("weather_code")] int WeatherCode);

public sealed record HourlyBlock(
    [property: JsonPropertyName("time")] IReadOnlyList<string>? Time,
    [property: JsonPropertyName("temperature_2m")] IReadOnlyList<double>? Temperature2m,
    [property: JsonPropertyName("precipitation_probability")] IReadOnlyList<int?>? PrecipitationProbability,
    [property: JsonPropertyName("weather_code")] IReadOnlyList<int>? WeatherCode);

public sealed record DailyBlock(
    [property: JsonPropertyName("time")] IReadOnlyList<string>? Time,
    [property: JsonPropertyName("weather_code")] IReadOnlyList<int>? WeatherCode,
    [property: JsonPropertyName("temperature_2m_max")] IReadOnlyList<double>? Temperature2mMax,
    [property: JsonPropertyName("temperature_2m_min")] IReadOnlyList<double>? Temperature2mMin,
    [property: JsonPropertyName("precipitation_probability_max")] IReadOnlyList<int?>? PrecipitationProbabilityMax);
