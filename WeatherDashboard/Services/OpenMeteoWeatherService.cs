using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

/// <summary>
/// <see cref="IWeatherService"/>의 Open-Meteo 구현체.
/// HttpClient + System.Text.Json 만 사용한다.
/// </summary>
public sealed class OpenMeteoWeatherService : IWeatherService
{
    private const string GeocodingBaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastBaseUrl = "https://api.open-meteo.com/v1/forecast";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public OpenMeteoWeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GeoLocation?> GeocodeAsync(
        string city,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("도시명은 비어 있을 수 없습니다.", nameof(city));
        }

        var result = await SearchFirstAsync(city, cancellationToken);

        // Open-Meteo Geocoding은 한글 입력을 검색하지 못하므로, 결과가 없으면
        // 주요 한국 도시에 한해 로마자 별칭으로 재시도한다.
        if (result is null)
        {
            var romanized = KoreanCityAliases.Resolve(city);
            if (romanized is not null)
            {
                result = await SearchFirstAsync(romanized, cancellationToken);
            }
        }

        if (result is null)
        {
            return null;
        }

        return new GeoLocation(
            result.Name,
            result.Latitude,
            result.Longitude,
            result.Country,
            result.Admin1,
            result.Timezone);
    }

    private async Task<GeocodingResultDto?> SearchFirstAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var url = $"{GeocodingBaseUrl}?name={Uri.EscapeDataString(name)}&count=1&language=ko";
        var dto = await GetJsonAsync<GeocodingResponseDto>(url, cancellationToken);
        return dto.Results?.FirstOrDefault();
    }

    public async Task<WeatherForecast> GetForecastAsync(
        GeoLocation location,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var lat = location.Latitude.ToString(CultureInfo.InvariantCulture);
        var lon = location.Longitude.ToString(CultureInfo.InvariantCulture);

        var url =
            $"{ForecastBaseUrl}?latitude={lat}&longitude={lon}" +
            "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code" +
            "&hourly=temperature_2m,precipitation_probability,weather_code" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
            "&timezone=auto&wind_speed_unit=ms";

        var dto = await GetJsonAsync<ForecastResponseDto>(url, cancellationToken);

        return MapForecast(location, dto);
    }

    public async Task<WeatherForecast> GetForecastByCityAsync(
        string city,
        CancellationToken cancellationToken = default)
    {
        var location = await GeocodeAsync(city, cancellationToken)
            ?? throw new WeatherServiceException($"도시를 찾을 수 없습니다: '{city}'");

        return await GetForecastAsync(location, cancellationToken);
    }

    private async Task<T> GetJsonAsync<T>(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new WeatherServiceException(
                    $"Open-Meteo 요청이 실패했습니다 ({(int)response.StatusCode} {response.ReasonPhrase}). 응답: {body}");
            }

            var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            if (result is null)
            {
                throw new WeatherServiceException("Open-Meteo 응답이 비어 있습니다.");
            }

            return result;
        }
        catch (WeatherServiceException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new WeatherServiceException("Open-Meteo 네트워크 요청 중 오류가 발생했습니다.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherServiceException("Open-Meteo 요청이 시간 초과되었습니다.", ex);
        }
        catch (JsonException ex)
        {
            throw new WeatherServiceException("Open-Meteo 응답을 파싱하지 못했습니다.", ex);
        }
    }

    private static WeatherForecast MapForecast(GeoLocation location, ForecastResponseDto dto)
    {
        if (dto.Current is null)
        {
            throw new WeatherServiceException("현재 날씨 데이터가 응답에 없습니다.");
        }

        var current = dto.Current;
        var currentWeather = new CurrentWeather(
            current.Time,
            current.Temperature2m,
            current.ApparentTemperature,
            current.RelativeHumidity2m,
            current.WindSpeed10m,
            current.WeatherCode,
            WeatherCodeMapper.Map(current.WeatherCode));

        var hourly = MapHourly(dto.Hourly);
        var daily = MapDaily(dto.Daily);

        return new WeatherForecast(location, currentWeather, hourly, daily);
    }

    private static IReadOnlyList<HourlyForecast> MapHourly(HourlyDto? hourly)
    {
        if (hourly is null)
        {
            return Array.Empty<HourlyForecast>();
        }

        var count = hourly.Time.Count;
        var list = new List<HourlyForecast>(count);
        for (var i = 0; i < count; i++)
        {
            var code = i < hourly.WeatherCode.Count ? hourly.WeatherCode[i] : 0;
            list.Add(new HourlyForecast(
                hourly.Time[i],
                i < hourly.Temperature2m.Count ? hourly.Temperature2m[i] : double.NaN,
                i < hourly.PrecipitationProbability.Count ? hourly.PrecipitationProbability[i] : null,
                code,
                WeatherCodeMapper.Map(code)));
        }

        return list;
    }

    private static IReadOnlyList<DailyForecast> MapDaily(DailyDto? daily)
    {
        if (daily is null)
        {
            return Array.Empty<DailyForecast>();
        }

        var count = daily.Time.Count;
        var list = new List<DailyForecast>(count);
        for (var i = 0; i < count; i++)
        {
            var code = i < daily.WeatherCode.Count ? daily.WeatherCode[i] : 0;
            list.Add(new DailyForecast(
                daily.Time[i],
                code,
                WeatherCodeMapper.Map(code),
                i < daily.Temperature2mMax.Count ? daily.Temperature2mMax[i] : double.NaN,
                i < daily.Temperature2mMin.Count ? daily.Temperature2mMin[i] : double.NaN,
                i < daily.PrecipitationProbabilityMax.Count ? daily.PrecipitationProbabilityMax[i] : null));
        }

        return list;
    }
}
