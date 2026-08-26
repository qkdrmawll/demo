using WeatherDashboard.Services;
using Xunit;

namespace WeatherDashboard.Tests;

public class CityAliasesTests
{
    [Theory]
    [InlineData("서울", "Seoul")]
    [InlineData("부산", "Busan")]
    [InlineData("제주", "제주시")]
    [InlineData(" 서울 ", "Seoul")]
    public void Resolve_KnownKoreanAlias_ReturnsMappedQuery(string input, string expected)
    {
        Assert.Equal(expected, CityAliases.Resolve(input));
    }

    [Theory]
    [InlineData("Tokyo", "Tokyo")]
    [InlineData("London", "London")]
    [InlineData("서울특별시", "서울특별시")]
    [InlineData("  Paris  ", "Paris")]
    public void Resolve_UnknownOrForeign_ReturnsTrimmedInput(string input, string expected)
    {
        Assert.Equal(expected, CityAliases.Resolve(input));
    }
}
