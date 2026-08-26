using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

/// <summary>
/// WMO weather interpretation code(WW)를 이모지 + 한글 설명으로 매핑한다.
/// 참고: https://open-meteo.com/en/docs (WMO Weather interpretation codes)
/// </summary>
public static class WeatherCodeMapper
{
    private static readonly IReadOnlyDictionary<int, (string Emoji, string Description)> CodeMap =
        new Dictionary<int, (string, string)>
        {
            [0] = ("☀️", "맑음"),
            [1] = ("🌤️", "대체로 맑음"),
            [2] = ("⛅", "부분적으로 흐림"),
            [3] = ("☁️", "흐림"),
            [45] = ("🌫️", "안개"),
            [48] = ("🌫️", "서리 안개"),
            [51] = ("🌦️", "약한 이슬비"),
            [53] = ("🌦️", "이슬비"),
            [55] = ("🌧️", "강한 이슬비"),
            [56] = ("🌨️", "약한 어는 이슬비"),
            [57] = ("🌨️", "강한 어는 이슬비"),
            [61] = ("🌦️", "약한 비"),
            [63] = ("🌧️", "비"),
            [65] = ("🌧️", "강한 비"),
            [66] = ("🌨️", "약한 어는 비"),
            [67] = ("🌨️", "강한 어는 비"),
            [71] = ("🌨️", "약한 눈"),
            [73] = ("❄️", "눈"),
            [75] = ("❄️", "강한 눈"),
            [77] = ("🌨️", "싸락눈"),
            [80] = ("🌦️", "약한 소나기"),
            [81] = ("🌧️", "소나기"),
            [82] = ("⛈️", "강한 소나기"),
            [85] = ("🌨️", "약한 소낙눈"),
            [86] = ("❄️", "강한 소낙눈"),
            [95] = ("⛈️", "뇌우"),
            [96] = ("⛈️", "약한 우박을 동반한 뇌우"),
            [99] = ("⛈️", "강한 우박을 동반한 뇌우"),
        };

    /// <summary>
    /// weather code에 해당하는 <see cref="WeatherCondition"/>을 반환한다.
    /// 알 수 없는 코드는 물음표 이모지와 "알 수 없음"으로 처리한다.
    /// </summary>
    public static WeatherCondition Map(int weatherCode)
    {
        if (CodeMap.TryGetValue(weatherCode, out var entry))
        {
            return new WeatherCondition(weatherCode, entry.Emoji, entry.Description);
        }

        return new WeatherCondition(weatherCode, "❓", "알 수 없음");
    }
}
