using System.Net;
using System.Text;
using WeatherDashboard.Services;
using Xunit;

namespace WeatherDashboard.Tests;

/// <summary>
/// 네트워크 없이 동작하는 서비스/파싱 단위 테스트.
/// <see cref="StubHttpMessageHandler"/>로 Open-Meteo 응답을 흉내내어
/// DTO 역직렬화와 매핑 로직을 검증한다.
/// </summary>
public class OpenMeteoWeatherServiceTests
{
    private const string GeocodingSeoulJson = """
        {
          "results": [
            {
              "name": "Seoul",
              "latitude": 37.566,
              "longitude": 126.9784,
              "country": "South Korea",
              "admin1": "Seoul",
              "timezone": "Asia/Seoul"
            }
          ]
        }
        """;

    private const string GeocodingEmptyJson = """{ "results": [] }""";

    private const string ForecastJson = """
        {
          "latitude": 37.566,
          "longitude": 126.9784,
          "timezone": "Asia/Seoul",
          "current": {
            "time": "2024-01-01T12:00",
            "temperature_2m": -3.5,
            "apparent_temperature": -8.0,
            "relative_humidity_2m": 55,
            "wind_speed_10m": 2.4,
            "weather_code": 3
          },
          "hourly": {
            "time": ["2024-01-01T12:00", "2024-01-01T13:00"],
            "temperature_2m": [-3.5, -2.9],
            "precipitation_probability": [10, null],
            "weather_code": [3, 61]
          },
          "daily": {
            "time": ["2024-01-01", "2024-01-02"],
            "weather_code": [3, 95],
            "temperature_2m_max": [1.2, 3.4],
            "temperature_2m_min": [-5.6, -4.3],
            "precipitation_probability_max": [20, null]
          }
        }
        """;

    private static OpenMeteoWeatherService CreateService(StubHttpMessageHandler handler) =>
        new(new HttpClient(handler));

    [Fact]
    public async Task GeocodeAsync_ParsesResult()
    {
        var handler = StubHttpMessageHandler.Ok(GeocodingSeoulJson);
        var service = CreateService(handler);

        var location = await service.GeocodeAsync("Seoul");

        Assert.NotNull(location);
        Assert.Equal("Seoul", location!.Name);
        Assert.Equal(37.566, location.Latitude, 3);
        Assert.Equal(126.9784, location.Longitude, 4);
        Assert.Equal("South Korea", location.Country);
        Assert.Equal("Asia/Seoul", location.Timezone);
    }

    [Fact]
    public async Task GeocodeAsync_KoreanCity_RetriesWithRomanizedAlias()
    {
        // 첫 요청(한글)은 빈 결과, 두 번째 요청(로마자)은 성공을 반환.
        var handler = new StubHttpMessageHandler(new Queue<string>(new[]
        {
            GeocodingEmptyJson,
            GeocodingSeoulJson,
        }));
        var service = CreateService(handler);

        var location = await service.GeocodeAsync("서울");

        Assert.NotNull(location);
        Assert.Equal("Seoul", location!.Name);
        Assert.Equal(2, handler.RequestCount);
        Assert.Contains("Seoul", handler.Requests[1]);
    }

    [Fact]
    public async Task GeocodeAsync_NoResults_ReturnsNull()
    {
        var handler = StubHttpMessageHandler.Ok(GeocodingEmptyJson);
        var service = CreateService(handler);

        var location = await service.GeocodeAsync("nowhere-xyz");

        Assert.Null(location);
    }

    [Fact]
    public async Task GeocodeAsync_BlankCity_Throws()
    {
        var service = CreateService(StubHttpMessageHandler.Ok(GeocodingEmptyJson));

        await Assert.ThrowsAsync<ArgumentException>(() => service.GeocodeAsync("  "));
    }

    [Fact]
    public async Task GetForecastByCityAsync_ParsesAndMapsAllSections()
    {
        // 지오코딩 → 예보 순으로 두 응답을 반환.
        var handler = new StubHttpMessageHandler(new Queue<string>(new[]
        {
            GeocodingSeoulJson,
            ForecastJson,
        }));
        var service = CreateService(handler);

        var forecast = await service.GetForecastByCityAsync("Seoul");

        // 현재
        Assert.Equal(-3.5, forecast.Current.Temperature, 1);
        Assert.Equal(55, forecast.Current.RelativeHumidity);
        Assert.Equal(3, forecast.Current.WeatherCode);
        Assert.Equal("흐림", forecast.Current.Condition.Description);

        // 시간별
        Assert.Equal(2, forecast.Hourly.Count);
        Assert.Equal(10, forecast.Hourly[0].PrecipitationProbability);
        Assert.Null(forecast.Hourly[1].PrecipitationProbability);
        Assert.Equal("약한 비", forecast.Hourly[1].Condition.Description);

        // 일별
        Assert.Equal(2, forecast.Daily.Count);
        Assert.All(forecast.Daily, d => Assert.True(d.TemperatureMax >= d.TemperatureMin));
        Assert.Equal("뇌우", forecast.Daily[1].Condition.Description);
        Assert.Null(forecast.Daily[1].PrecipitationProbabilityMax);
    }

    [Fact]
    public async Task GetForecastByCityAsync_UnknownCity_ThrowsWeatherServiceException()
    {
        var handler = StubHttpMessageHandler.Ok(GeocodingEmptyJson);
        var service = CreateService(handler);

        await Assert.ThrowsAsync<WeatherServiceException>(
            () => service.GetForecastByCityAsync("nowhere-xyz"));
    }

    [Fact]
    public async Task GetForecastByCityAsync_HttpError_ThrowsWeatherServiceException()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.InternalServerError, "boom");
        var service = CreateService(handler);

        await Assert.ThrowsAsync<WeatherServiceException>(
            () => service.GetForecastByCityAsync("Seoul"));
    }

    /// <summary>
    /// 미리 준비한 JSON 본문을 순서대로 반환하는 테스트용 HttpMessageHandler.
    /// </summary>
    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<string> _responses;
        private readonly HttpStatusCode _statusCode;

        public StubHttpMessageHandler(Queue<string> responses)
        {
            _responses = responses;
            _statusCode = HttpStatusCode.OK;
        }

        public StubHttpMessageHandler(HttpStatusCode statusCode, string body)
        {
            _responses = new Queue<string>(new[] { body });
            _statusCode = statusCode;
        }

        public static StubHttpMessageHandler Ok(string body) =>
            new(new Queue<string>(new[] { body }));

        public List<string> Requests { get; } = new();

        public int RequestCount => Requests.Count;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request.RequestUri?.ToString() ?? string.Empty);

            var body = _responses.Count > 0 ? _responses.Dequeue() : "{}";
            var response = new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };

            return Task.FromResult(response);
        }
    }
}

/// <summary>
/// <see cref="KoreanCityAliases"/> 순수 단위 테스트.
/// </summary>
public class KoreanCityAliasesTests
{
    [Theory]
    [InlineData("서울", "Seoul")]
    [InlineData("부산", "Busan")]
    [InlineData("제주시", "Jeju")]
    [InlineData(" 인천 ", "Incheon")]
    public void Resolve_KnownCity_ReturnsRomanized(string input, string expected)
    {
        Assert.Equal(expected, KoreanCityAliases.Resolve(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Atlantis")]
    public void Resolve_UnknownOrBlank_ReturnsNull(string input)
    {
        Assert.Null(KoreanCityAliases.Resolve(input));
    }
}
