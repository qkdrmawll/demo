using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

public sealed class WeatherService : IWeatherService
{
    private const string GeocodingUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(HttpClient http, ILogger<WeatherService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Result<WeatherReport>> GetWeatherAsync(string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return Result<WeatherReport>.Failure("도시 이름을 입력해 주세요.");
        }

        GeocodingResult? location;
        try
        {
            location = await GeocodeAsync(city.Trim(), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Geocoding failed for {City}", city);
            return Result<WeatherReport>.Failure("도시 위치를 조회하는 중 오류가 발생했습니다. 네트워크 상태를 확인해 주세요.");
        }

        if (location is null)
        {
            return Result<WeatherReport>.Failure($"'{city}'에 해당하는 도시를 찾을 수 없습니다. 도시 이름을 확인해 주세요.");
        }

        try
        {
            var forecast = await GetForecastAsync(location, cancellationToken);
            if (forecast is null)
            {
                return Result<WeatherReport>.Failure("예보 데이터를 불러오지 못했습니다.");
            }

            var report = WeatherMapper.BuildReport(location, forecast);
            return Result<WeatherReport>.Success(report);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Forecast failed for {City}", city);
            return Result<WeatherReport>.Failure("날씨 정보를 불러오는 중 오류가 발생했습니다. 잠시 후 다시 시도해 주세요.");
        }
    }

    private async Task<GeocodingResult?> GeocodeAsync(string city, CancellationToken cancellationToken)
    {
        var query = CityAliases.Resolve(city);
        var url = $"{GeocodingUrl}?name={Uri.EscapeDataString(query)}&count=1&language=ko&format=json";
        var response = await _http.GetFromJsonAsync<GeocodingResponse>(url, JsonOptions, cancellationToken);
        return response?.Results is { Count: > 0 } results ? results[0] : null;
    }

    private async Task<ForecastResponse?> GetForecastAsync(GeocodingResult location, CancellationToken cancellationToken)
    {
        var lat = location.Latitude.ToString(CultureInfo.InvariantCulture);
        var lon = location.Longitude.ToString(CultureInfo.InvariantCulture);

        var url = $"{ForecastUrl}?latitude={lat}&longitude={lon}" +
                  "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code" +
                  "&hourly=temperature_2m,precipitation_probability,weather_code" +
                  "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
                  "&timezone=auto&wind_speed_unit=ms&forecast_days=6";

        return await _http.GetFromJsonAsync<ForecastResponse>(url, JsonOptions, cancellationToken);
    }
}
