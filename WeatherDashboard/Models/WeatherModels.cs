namespace WeatherDashboard.Models;

/// <summary>
/// 지오코딩 결과로 얻은 위치 정보.
/// </summary>
public record GeoLocation(
    string Name,
    double Latitude,
    double Longitude,
    string? Country,
    string? Admin1,
    string? Timezone);

/// <summary>
/// WMO weather code에 대한 이모지 + 한글 설명.
/// </summary>
public record WeatherCondition(int Code, string Emoji, string Description);

/// <summary>
/// 현재 날씨.
/// </summary>
public record CurrentWeather(
    DateTimeOffset Time,
    double Temperature,
    double ApparentTemperature,
    int RelativeHumidity,
    double WindSpeed,
    int WeatherCode,
    WeatherCondition Condition);

/// <summary>
/// 시간별 예보 항목.
/// </summary>
public record HourlyForecast(
    DateTimeOffset Time,
    double Temperature,
    int? PrecipitationProbability,
    int WeatherCode,
    WeatherCondition Condition);

/// <summary>
/// 일별 예보 항목.
/// </summary>
public record DailyForecast(
    DateOnly Date,
    int WeatherCode,
    WeatherCondition Condition,
    double TemperatureMax,
    double TemperatureMin,
    int? PrecipitationProbabilityMax);

/// <summary>
/// 특정 위치에 대한 통합 예보 결과.
/// </summary>
public record WeatherForecast(
    GeoLocation Location,
    CurrentWeather Current,
    IReadOnlyList<HourlyForecast> Hourly,
    IReadOnlyList<DailyForecast> Daily);
