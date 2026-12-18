using System.Text.Json;
using Pure.Primitives.Abstractions.Char;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Char = Primitives.Char.Char;

public sealed record CharConverterTests
{
    [Theory]
    [InlineData('a', "\"a\"")]
    [InlineData('"', "\"\\u0022\"")]
    [InlineData('ж', "\"\\u0436\"")]
    public void Write(char value, string expected)
    {
        Assert.Equal(expected, new Json().Text<IChar>(new Char(value)));
    }

    [Theory]
    [InlineData("\"a\"", 'a')]
    [InlineData("\"\\u0022\"", '"')]
    [InlineData("\"ж\"", 'ж')]
    public void Read(string json, char expected)
    {
        Assert.Equal(expected, new Json().Value<IChar>(json).CharValue);
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"ab\"")]
    [InlineData("1")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IChar>(json));
    }

    [Fact]
    public void ThrowJsonExceptionOnNullToken()
    {
        _ = Assert.Throws<JsonException>(() =>
        {
            Utf8JsonReader reader = new Utf8JsonReader("null"u8);
            _ = reader.Read();
            _ = new CharConverter().Read(
                ref reader,
                typeof(IChar),
                new JsonSerializerOptions()
            );
        });
    }
}
