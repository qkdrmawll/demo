namespace WeatherDashboard.Services;

/// <summary>
/// 날씨 서비스에서 네트워크 호출 또는 응답 파싱이 실패했을 때 발생하는 예외.
/// </summary>
public sealed class WeatherServiceException : Exception
{
    public WeatherServiceException(string message) : base(message)
    {
    }

    public WeatherServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
