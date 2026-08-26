namespace WeatherDashboard.Models;

/// <summary>Emoji + Korean description for a WMO weather interpretation code.</summary>
public sealed record WeatherCodeInfo(int Code, string Emoji, string Description);

/// <summary>
/// Maps WMO weather interpretation codes (as returned by Open-Meteo's
/// <c>weather_code</c> field) to an emoji and Korean description.
/// Reference: https://open-meteo.com/en/docs (WMO Weather interpretation codes).
/// </summary>
public static class WeatherCodes
{
    private static readonly IReadOnlyDictionary<int, WeatherCodeInfo> Map = new Dictionary<int, WeatherCodeInfo>
    {
        [0] = new(0, "☀️", "맑음"),
        [1] = new(1, "🌤️", "대체로 맑음"),
        [2] = new(2, "⛅", "부분적으로 흐림"),
        [3] = new(3, "☁️", "흐림"),
        [45] = new(45, "🌫️", "안개"),
        [48] = new(48, "🌫️", "서리 안개"),
        [51] = new(51, "🌦️", "약한 이슬비"),
        [53] = new(53, "🌦️", "이슬비"),
        [55] = new(55, "🌧️", "강한 이슬비"),
        [56] = new(56, "🌧️", "약한 어는 이슬비"),
        [57] = new(57, "🌧️", "강한 어는 이슬비"),
        [61] = new(61, "🌦️", "약한 비"),
        [63] = new(63, "🌧️", "비"),
        [65] = new(65, "🌧️", "강한 비"),
        [66] = new(66, "🌧️", "약한 어는 비"),
        [67] = new(67, "🌧️", "강한 어는 비"),
        [71] = new(71, "🌨️", "약한 눈"),
        [73] = new(73, "🌨️", "눈"),
        [75] = new(75, "❄️", "강한 눈"),
        [77] = new(77, "🌨️", "싸락눈"),
        [80] = new(80, "🌦️", "약한 소나기"),
        [81] = new(81, "🌧️", "소나기"),
        [82] = new(82, "⛈️", "강한 소나기"),
        [85] = new(85, "🌨️", "약한 소낙눈"),
        [86] = new(86, "❄️", "강한 소낙눈"),
        [95] = new(95, "⛈️", "뇌우"),
        [96] = new(96, "⛈️", "우박을 동반한 약한 뇌우"),
        [99] = new(99, "⛈️", "우박을 동반한 강한 뇌우"),
    };

    private static readonly WeatherCodeInfo Unknown = new(-1, "❓", "알 수 없음");

    public static WeatherCodeInfo Describe(int code) =>
        Map.TryGetValue(code, out var info) ? info : Unknown with { Code = code };
}
