namespace WeatherDashboard.Services;

/// <summary>
/// Open-Meteo Geocoding API는 한글(한국어 표기)로는 도시를 검색하지 못하고
/// 로마자 이름만 인덱싱한다. (language=ko 는 검색어가 아니라 결과 표기 언어에만 영향)
/// 따라서 주요 한국 도시에 한해 한글 → 로마자 별칭을 제공한다.
/// </summary>
public static class KoreanCityAliases
{
    private static readonly IReadOnlyDictionary<string, string> Aliases =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["서울"] = "Seoul",
            ["서울특별시"] = "Seoul",
            ["부산"] = "Busan",
            ["부산광역시"] = "Busan",
            ["인천"] = "Incheon",
            ["대구"] = "Daegu",
            ["대전"] = "Daejeon",
            ["광주"] = "Gwangju",
            ["울산"] = "Ulsan",
            ["세종"] = "Sejong",
            ["수원"] = "Suwon",
            ["성남"] = "Seongnam",
            ["고양"] = "Goyang",
            ["용인"] = "Yongin",
            ["창원"] = "Changwon",
            ["청주"] = "Cheongju",
            ["전주"] = "Jeonju",
            ["천안"] = "Cheonan",
            ["안산"] = "Ansan",
            ["안양"] = "Anyang",
            ["포항"] = "Pohang",
            ["제주"] = "Jeju",
            ["제주시"] = "Jeju",
            ["춘천"] = "Chuncheon",
            ["강릉"] = "Gangneung",
            ["원주"] = "Wonju",
            ["목포"] = "Mokpo",
            ["여수"] = "Yeosu",
            ["경주"] = "Gyeongju",
            ["김해"] = "Gimhae",
            ["평택"] = "Pyeongtaek",
        };

    /// <summary>
    /// 한글 도시명에 대응하는 로마자 검색어를 반환한다. 없으면 <c>null</c>.
    /// </summary>
    public static string? Resolve(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return null;
        }

        return Aliases.TryGetValue(city.Trim(), out var romanized) ? romanized : null;
    }
}
