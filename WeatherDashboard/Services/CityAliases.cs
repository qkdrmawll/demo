namespace WeatherDashboard.Services;

/// <summary>
/// Open-Meteo's geocoding stores Korean metros under their full names
/// (e.g. "서울특별시"), so short colloquial inputs like "서울" or "부산"
/// return no match. This curated alias map rewrites common Korean city
/// names to a query the geocoding API resolves correctly. Matching is
/// case-insensitive and whitespace-trimmed.
/// </summary>
public static class CityAliases
{
    private static readonly IReadOnlyDictionary<string, string> Aliases =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["서울"] = "Seoul",
            ["서울시"] = "Seoul",
            ["부산"] = "Busan",
            ["인천"] = "Incheon",
            ["대구"] = "Daegu",
            ["대전"] = "Daejeon",
            ["광주"] = "Gwangju",
            ["울산"] = "Ulsan",
            ["세종"] = "Sejong",
            ["수원"] = "Suwon",
            ["제주"] = "제주시",
        };

    /// <summary>Returns the aliased query if one exists, otherwise the trimmed input.</summary>
    public static string Resolve(string city)
    {
        var trimmed = city.Trim();
        return Aliases.TryGetValue(trimmed, out var alias) ? alias : trimmed;
    }
}
