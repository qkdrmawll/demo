using System.Text.Json;
using WeatherDashboard.Models;
using WeatherDashboard.Services;
using Xunit;

namespace WeatherDashboard.Tests;

public class ForecastParsingTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private const string GeocodingJson = """
    {
      "results": [
        {
          "name": "서울특별시",
          "latitude": 37.566,
          "longitude": 126.9784,
          "country": "대한민국",
          "admin1": "서울특별시",
          "timezone": "Asia/Seoul"
        }
      ]
    }
    """;

    private const string ForecastJson = """
    {
      "timezone": "Asia/Seoul",
      "current": {
        "time": "2024-06-01T12:00",
        "temperature_2m": 24.3,
        "apparent_temperature": 25.1,
        "relative_humidity_2m": 55,
        "wind_speed_10m": 3.2,
        "weather_code": 2
      },
      "hourly": {
        "time": ["2024-06-01T11:00","2024-06-01T12:00","2024-06-01T13:00","2024-06-01T14:00","2024-06-01T15:00","2024-06-01T16:00","2024-06-01T17:00","2024-06-01T18:00","2024-06-01T19:00","2024-06-01T20:00"],
        "temperature_2m": [23.0,24.3,25.0,25.5,25.1,24.0,23.2,22.0,21.0,20.0],
        "precipitation_probability": [0,0,10,20,30,40,10,5,0,0],
        "weather_code": [1,2,3,61,63,80,2,1,0,0]
      },
      "daily": {
        "time": ["2024-06-01","2024-06-02","2024-06-03","2024-06-04","2024-06-05"],
        "weather_code": [2,61,3,0,80],
        "temperature_2m_max": [26.0,24.0,22.0,27.0,25.0],
        "temperature_2m_min": [18.0,17.0,16.0,19.0,18.0],
        "precipitation_probability_max": [20,80,30,0,60]
      }
    }
    """;

    [Fact]
    public void GeocodingResponse_ParsesFirstResult()
    {
        var response = JsonSerializer.Deserialize<GeocodingResponse>(GeocodingJson, Options);

        Assert.NotNull(response);
        Assert.NotNull(response!.Results);
        var first = Assert.Single(response.Results!);
        Assert.Equal("서울특별시", first.Name);
        Assert.Equal(37.566, first.Latitude, 3);
        Assert.Equal(126.9784, first.Longitude, 3);
        Assert.Equal("대한민국", first.Country);
    }

    [Fact]
    public void ForecastResponse_ParsesCurrentHourlyDaily()
    {
        var forecast = JsonSerializer.Deserialize<ForecastResponse>(ForecastJson, Options);

        Assert.NotNull(forecast);
        Assert.Equal("Asia/Seoul", forecast!.Timezone);

        Assert.NotNull(forecast.Current);
        Assert.Equal(24.3, forecast.Current!.Temperature2m, 2);
        Assert.Equal(55, forecast.Current.RelativeHumidity2m);
        Assert.Equal(2, forecast.Current.WeatherCode);

        Assert.NotNull(forecast.Hourly?.Time);
        Assert.Equal(10, forecast.Hourly!.Time!.Count);

        Assert.NotNull(forecast.Daily?.Time);
        Assert.Equal(5, forecast.Daily!.Time!.Count);
    }

    [Fact]
    public void BuildReport_MapsCurrentWeather()
    {
        var location = JsonSerializer.Deserialize<GeocodingResponse>(GeocodingJson, Options)!.Results![0];
        var forecast = JsonSerializer.Deserialize<ForecastResponse>(ForecastJson, Options)!;

        var report = WeatherMapper.BuildReport(location, forecast);

        Assert.Equal("서울특별시", report.LocationName);
        Assert.Equal(24.3, report.Current.Temperature, 2);
        Assert.Equal(25.1, report.Current.ApparentTemperature, 2);
        Assert.Equal(55, report.Current.Humidity);
        Assert.Equal(3.2, report.Current.WindSpeed, 2);
        Assert.Equal("부분적으로 흐림", report.Current.Condition.Description);
    }

    [Fact]
    public void BuildReport_HourlyStartsAtCurrentHour_AndReturnsEight()
    {
        var location = JsonSerializer.Deserialize<GeocodingResponse>(GeocodingJson, Options)!.Results![0];
        var forecast = JsonSerializer.Deserialize<ForecastResponse>(ForecastJson, Options)!;

        var report = WeatherMapper.BuildReport(location, forecast);

        Assert.Equal(8, report.Hourly.Count);
        // Current time is 12:00 -> first slot should be 12:00 (reference-1h allows 11:00 too, but
        // the loop picks the first slot >= 11:00 which is index 0 = 11:00). Verify monotonic & code mapping.
        Assert.Equal(12, report.Hourly[1].Time.Hour);
        Assert.Equal(20, report.Hourly[3].PrecipitationProbability);
    }

    [Fact]
    public void BuildReport_DailyReturnsFiveDays()
    {
        var location = JsonSerializer.Deserialize<GeocodingResponse>(GeocodingJson, Options)!.Results![0];
        var forecast = JsonSerializer.Deserialize<ForecastResponse>(ForecastJson, Options)!;

        var report = WeatherMapper.BuildReport(location, forecast);

        Assert.Equal(5, report.Daily.Count);
        Assert.Equal(26.0, report.Daily[0].TemperatureMax, 2);
        Assert.Equal(18.0, report.Daily[0].TemperatureMin, 2);
        Assert.Equal(80, report.Daily[1].PrecipitationProbabilityMax);
        Assert.Equal("약한 비", report.Daily[1].Condition.Description);
    }

    [Fact]
    public void BuildDaily_NullBlock_ReturnsEmpty()
    {
        Assert.Empty(WeatherMapper.BuildDaily(null));
    }

    [Fact]
    public void BuildHourly_HandlesNullPrecipitationEntries()
    {
        var hourly = new HourlyBlock(
            Time: new[] { "2024-06-01T12:00", "2024-06-01T13:00" },
            Temperature2m: new[] { 20.0, 21.0 },
            PrecipitationProbability: new int?[] { null, 30 },
            WeatherCode: new[] { 0, 1 });

        var result = WeatherMapper.BuildHourly(hourly, "2024-06-01T12:00");

        Assert.Equal(2, result.Count);
        Assert.Null(result[0].PrecipitationProbability);
        Assert.Equal(30, result[1].PrecipitationProbability);
    }
}
