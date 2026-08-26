using System.Globalization;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

/// <summary>Pure mapping from Open-Meteo DTOs to the UI-facing <see cref="WeatherReport"/>.</summary>
public static class WeatherMapper
{
    public const int HourlyCount = 8;
    public const int DailyCount = 5;

    public static WeatherReport BuildReport(GeocodingResult location, ForecastResponse forecast)
    {
        if (forecast.Current is null)
        {
            throw new InvalidOperationException("예보 응답에 현재 날씨 데이터가 없습니다.");
        }

        var current = new CurrentWeather(
            forecast.Current.Temperature2m,
            forecast.Current.ApparentTemperature,
            forecast.Current.RelativeHumidity2m,
            forecast.Current.WindSpeed10m,
            forecast.Current.WeatherCode);

        var hourly = BuildHourly(forecast.Hourly, forecast.Current.Time);
        var daily = BuildDaily(forecast.Daily);

        return new WeatherReport(
            location.Name,
            location.Country,
            location.Admin1,
            forecast.Timezone,
            current,
            hourly,
            daily);
    }

    public static IReadOnlyList<HourlyForecast> BuildHourly(HourlyBlock? hourly, string? currentTime)
    {
        if (hourly?.Time is null || hourly.Temperature2m is null || hourly.WeatherCode is null)
        {
            return Array.Empty<HourlyForecast>();
        }

        var reference = ParseLocalTime(currentTime) ?? DateTime.Now;
        var count = hourly.Time.Count;

        // Find the first hourly slot at or after the current hour.
        var startIndex = 0;
        for (var i = 0; i < count; i++)
        {
            var t = ParseLocalTime(hourly.Time[i]);
            if (t is not null && t.Value >= reference.AddHours(-1))
            {
                startIndex = i;
                break;
            }
            startIndex = i;
        }

        var result = new List<HourlyForecast>(HourlyCount);
        for (var i = startIndex; i < count && result.Count < HourlyCount; i++)
        {
            var time = ParseLocalTime(hourly.Time[i]);
            if (time is null || i >= hourly.Temperature2m.Count || i >= hourly.WeatherCode.Count)
            {
                continue;
            }

            var precip = hourly.PrecipitationProbability is not null && i < hourly.PrecipitationProbability.Count
                ? hourly.PrecipitationProbability[i]
                : null;

            result.Add(new HourlyForecast(
                time.Value,
                hourly.Temperature2m[i],
                precip,
                hourly.WeatherCode[i]));
        }

        return result;
    }

    public static IReadOnlyList<DailyForecast> BuildDaily(DailyBlock? daily)
    {
        if (daily?.Time is null || daily.WeatherCode is null ||
            daily.Temperature2mMax is null || daily.Temperature2mMin is null)
        {
            return Array.Empty<DailyForecast>();
        }

        var count = Math.Min(daily.Time.Count, DailyCount);
        var result = new List<DailyForecast>(count);
        for (var i = 0; i < count; i++)
        {
            if (!DateOnly.TryParse(daily.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                continue;
            }

            if (i >= daily.WeatherCode.Count || i >= daily.Temperature2mMax.Count || i >= daily.Temperature2mMin.Count)
            {
                continue;
            }

            var precip = daily.PrecipitationProbabilityMax is not null && i < daily.PrecipitationProbabilityMax.Count
                ? daily.PrecipitationProbabilityMax[i]
                : null;

            result.Add(new DailyForecast(
                date,
                daily.Temperature2mMax[i],
                daily.Temperature2mMin[i],
                precip,
                daily.WeatherCode[i]));
        }

        return result;
    }

    private static DateTime? ParseLocalTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
            ? dt
            : null;
    }
}
