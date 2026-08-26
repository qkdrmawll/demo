using WeatherDashboard.Models;
using WeatherDashboard.Services;
using Xunit;

namespace WeatherDashboard.Tests;

/// <summary>
/// WMO weather code 매핑에 대한 순수 단위 테스트 (네트워크 불필요).
/// </summary>
public class WeatherCodeMapperTests
{
    [Theory]
    [InlineData(0, "맑음")]
    [InlineData(3, "흐림")]
    [InlineData(61, "약한 비")]
    [InlineData(95, "뇌우")]
    public void Map_KnownCode_ReturnsExpectedDescription(int code, string expected)
    {
        var condition = WeatherCodeMapper.Map(code);

        Assert.Equal(code, condition.Code);
        Assert.Equal(expected, condition.Description);
        Assert.False(string.IsNullOrWhiteSpace(condition.Emoji));
    }

    [Fact]
    public void Map_UnknownCode_ReturnsUnknown()
    {
        var condition = WeatherCodeMapper.Map(9999);

        Assert.Equal("알 수 없음", condition.Description);
        Assert.Equal("❓", condition.Emoji);
    }
}

/// <summary>
/// 실제 Open-Meteo API를 호출하여 파싱을 검증하는 통합 테스트.
/// 네트워크가 필요하므로 "Integration" Trait으로 표시한다.
/// </summary>
[Trait("Category", "Integration")]
public class OpenMeteoWeatherServiceIntegrationTests
{
    private static OpenMeteoWeatherService CreateService() =>
        new(new HttpClient { Timeout = TimeSpan.FromSeconds(20) });

    [Theory]
    [InlineData("서울")]
    [InlineData("Tokyo")]
    [InlineData("London")]
    public async Task GeocodeAsync_KnownCity_ReturnsLocation(string city)
    {
        var service = CreateService();

        var location = await service.GeocodeAsync(city);

        Assert.NotNull(location);
        Assert.InRange(location!.Latitude, -90, 90);
        Assert.InRange(location.Longitude, -180, 180);
        Assert.False(string.IsNullOrWhiteSpace(location.Name));
    }

    [Fact]
    public async Task GeocodeAsync_NonexistentCity_ReturnsNull()
    {
        var service = CreateService();

        var location = await service.GeocodeAsync("asdkjfhqwlekjrhqwe");

        Assert.Null(location);
    }

    [Fact]
    public async Task GetForecastByCityAsync_Seoul_ParsesAllSections()
    {
        var service = CreateService();

        var forecast = await service.GetForecastByCityAsync("서울");

        // 현재
        Assert.NotNull(forecast.Current);
        Assert.InRange(forecast.Current.Temperature, -60, 60);
        Assert.InRange(forecast.Current.RelativeHumidity, 0, 100);
        Assert.False(string.IsNullOrWhiteSpace(forecast.Current.Condition.Description));

        // 시간별 / 일별
        Assert.NotEmpty(forecast.Hourly);
        Assert.NotEmpty(forecast.Daily);
        Assert.All(forecast.Daily, d => Assert.True(d.TemperatureMax >= d.TemperatureMin));
    }

    [Fact]
    public async Task GetForecastByCityAsync_UnknownCity_ThrowsWeatherServiceException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<WeatherServiceException>(
            () => service.GetForecastByCityAsync("asdkjfhqwlekjrhqwe"));
    }
}
