using WeatherDashboard.Models;
using Xunit;

namespace WeatherDashboard.Tests;

public class WeatherCodesTests
{
    [Theory]
    [InlineData(0, "☀️", "맑음")]
    [InlineData(2, "⛅", "부분적으로 흐림")]
    [InlineData(3, "☁️", "흐림")]
    [InlineData(45, "🌫️", "안개")]
    [InlineData(61, "🌦️", "약한 비")]
    [InlineData(63, "🌧️", "비")]
    [InlineData(71, "🌨️", "약한 눈")]
    [InlineData(95, "⛈️", "뇌우")]
    public void Describe_KnownCodes_ReturnsExpectedEmojiAndDescription(int code, string emoji, string description)
    {
        var info = WeatherCodes.Describe(code);

        Assert.Equal(code, info.Code);
        Assert.Equal(emoji, info.Emoji);
        Assert.Equal(description, info.Description);
    }

    [Fact]
    public void Describe_UnknownCode_ReturnsUnknownWithCodePreserved()
    {
        var info = WeatherCodes.Describe(1234);

        Assert.Equal(1234, info.Code);
        Assert.Equal("❓", info.Emoji);
        Assert.Equal("알 수 없음", info.Description);
    }

    [Fact]
    public void Describe_EveryKnownCode_HasNonEmptyEmojiAndDescription()
    {
        int[] codes = { 0, 1, 2, 3, 45, 48, 51, 53, 55, 56, 57, 61, 63, 65, 66, 67, 71, 73, 75, 77, 80, 81, 82, 85, 86, 95, 96, 99 };

        foreach (var code in codes)
        {
            var info = WeatherCodes.Describe(code);
            Assert.False(string.IsNullOrWhiteSpace(info.Emoji), $"Emoji missing for {code}");
            Assert.False(string.IsNullOrWhiteSpace(info.Description), $"Description missing for {code}");
        }
    }
}
