using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

public interface IWeatherService
{
    /// <summary>
    /// Resolves a city name (Korean or English) to coordinates and returns the
    /// current, hourly and daily forecast. Errors are returned as a failed
    /// <see cref="Result{T}"/> rather than thrown.
    /// </summary>
    Task<Result<WeatherReport>> GetWeatherAsync(string city, CancellationToken cancellationToken = default);
}
