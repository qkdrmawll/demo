using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

/// <summary>
/// Open-Meteo 기반 날씨 조회 서비스.
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// 도시명을 위/경도로 변환한다. 결과가 없으면 <c>null</c>을 반환한다.
    /// </summary>
    /// <exception cref="WeatherServiceException">네트워크/파싱 오류 시.</exception>
    Task<GeoLocation?> GeocodeAsync(string city, CancellationToken cancellationToken = default);

    /// <summary>
    /// 위/경도에 대한 현재/시간별/일별 예보를 조회한다.
    /// </summary>
    /// <exception cref="WeatherServiceException">네트워크/파싱 오류 시.</exception>
    Task<WeatherForecast> GetForecastAsync(
        GeoLocation location,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 도시명으로 지오코딩 후 예보까지 한 번에 조회한다.
    /// </summary>
    /// <exception cref="WeatherServiceException">도시를 찾지 못하거나 네트워크/파싱 오류 시.</exception>
    Task<WeatherForecast> GetForecastByCityAsync(
        string city,
        CancellationToken cancellationToken = default);
}
