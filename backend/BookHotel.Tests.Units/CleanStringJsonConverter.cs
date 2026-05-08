using BookHotelApi.Utils;

namespace BookHotel.UnitTests;

public class StringCleanerTests
{
    [Fact]
    public void CleanShouldTrimAndNormalizeSpaces()
    {
        var input = "   Hello   \t World \n ";

        var result = StringCleaner.Clean(input);

        Assert.Equal("Hello World", result);
    }

    [Fact]
    public void CleanShouldRemoveControlCharacters()
    {
        var input = "Hello\u0001World";

        var result = StringCleaner.Clean(input);

        Assert.Equal("HelloWorld", result);
    }

    [Fact]
    public void CleanShouldReturnNullWhenInputIsNull()
    {
        var result = StringCleaner.Clean(null);

        Assert.Null(result);
    }

    [Fact]
    public void CleanShouldHandleUnicodeNormalization()
    {
        var input = "ｅxample"; // full-width e

        var result = StringCleaner.Clean(input);

        Assert.Equal("example", result);
    }
}
