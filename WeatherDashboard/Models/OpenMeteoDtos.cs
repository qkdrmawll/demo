using System.Text.Json.Serialization;

namespace WeatherDashboard.Models;

// Open-Meteo API 응답을 역직렬화하기 위한 내부 DTO들.
// 참고: https://open-meteo.com/en/docs

internal sealed record GeocodingResponseDto
{
    [JsonPropertyName("results")]
    public List<GeocodingResultDto>? Results { get; init; }
}

internal sealed record GeocodingResultDto
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonPropertyName("admin1")]
    public string? Admin1 { get; init; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }
}

internal sealed record ForecastResponseDto
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    [JsonPropertyName("current")]
    public CurrentDto? Current { get; init; }

    [JsonPropertyName("hourly")]
    public HourlyDto? Hourly { get; init; }

    [JsonPropertyName("daily")]
    public DailyDto? Daily { get; init; }
}

internal sealed record CurrentDto
{
    [JsonPropertyName("time")]
    public DateTimeOffset Time { get; init; }

    [JsonPropertyName("temperature_2m")]
    public double Temperature2m { get; init; }

    [JsonPropertyName("apparent_temperature")]
    public double ApparentTemperature { get; init; }

    [JsonPropertyName("relative_humidity_2m")]
    public int RelativeHumidity2m { get; init; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed10m { get; init; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; init; }
}

internal sealed record HourlyDto
{
    [JsonPropertyName("time")]
    public List<DateTimeOffset> Time { get; init; } = new();

    [JsonPropertyName("temperature_2m")]
    public List<double> Temperature2m { get; init; } = new();

    [JsonPropertyName("precipitation_probability")]
    public List<int?> PrecipitationProbability { get; init; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; init; } = new();
}

internal sealed record DailyDto
{
    [JsonPropertyName("time")]
    public List<DateOnly> Time { get; init; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; init; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> Temperature2mMax { get; init; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> Temperature2mMin { get; init; } = new();

    [JsonPropertyName("precipitation_probability_max")]
    public List<int?> PrecipitationProbabilityMax { get; init; } = new();
}
