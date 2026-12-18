using System.Text.Json;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record BoolConverterTests
{
    [Fact]
    public void WriteTrue()
    {
        Assert.Equal("true", new Json().Text<IBool>(new True()));
    }

    [Fact]
    public void WriteFalse()
    {
        Assert.Equal("false", new Json().Text<IBool>(new False()));
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public void Read(string json, bool expected)
    {
        Assert.Equal(expected, new Json().Value<IBool>(json).BoolValue);
    }

    [Theory]
    [InlineData("\"true\"")]
    [InlineData("1")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IBool>(json));
    }
}
