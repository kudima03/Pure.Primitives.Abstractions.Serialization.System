using System.Text.Json;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using String = Primitives.String.String;

public sealed record StringConverterTests
{
    [Theory]
    [InlineData("", "\"\"")]
    [InlineData("text", "\"text\"")]
    [InlineData("a\"b\n", "\"a\\u0022b\\n\"")]
    public void Write(string value, string expected)
    {
        Assert.Equal(expected, new Json().Text<IString>(new String(value)));
    }

    [Theory]
    [InlineData("\"\"", "")]
    [InlineData("\"text\"", "text")]
    [InlineData("\"a\\\"b\\n\"", "a\"b\n")]
    public void Read(string json, string expected)
    {
        Assert.Equal(expected, new Json().Value<IString>(json).TextValue);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IString>(json));
    }
}
