using System.Text.Json;
using Pure.Primitives.Abstractions.Date;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Date = Primitives.Date.Date;

public sealed record DateConverterTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void WriteInAnyCulture(string culture)
    {
        Assert.Equal(
            "\"2026-07-22\"",
            new Json().Text<IDate>(new Date(new DateOnly(2026, 7, 22)), culture)
        );
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void ReadInAnyCulture(string culture)
    {
        IDate date = new Json().Value<IDate>("\"2026-07-22\"", culture);

        Assert.Equal(2026, date.Year.NumberValue);
        Assert.Equal(7, date.Month.NumberValue);
        Assert.Equal(22, date.Day.NumberValue);
    }

    [Theory]
    [InlineData("\"0001-01-01\"")]
    [InlineData("\"2024-02-29\"")]
    [InlineData("\"9999-12-31\"")]
    public void RoundTrip(string json)
    {
        Assert.Equal(json, new Json().Text(new Json().Value<IDate>(json)));
    }

    [Theory]
    [InlineData("\"2026-07-22T00:00:00\"")]
    [InlineData("\"2026-07-22T01:00:00Z\"")]
    [InlineData("\"2026-07-22T01:00:00+03:00\"")]
    [InlineData("\"2025-02-29\"")]
    [InlineData("\"0000-01-01\"")]
    [InlineData("\"10000-01-01\"")]
    [InlineData("\"2026-7-22\"")]
    [InlineData("\"20260722\"")]
    [InlineData("\"22.07.2026\"")]
    [InlineData("\"7/22/2026\"")]
    [InlineData("\" 2026-07-22\"")]
    [InlineData("\"2026-07-22 \"")]
    [InlineData("\"2026-07-22\\u0000\"")]
    [InlineData("\"\"")]
    [InlineData("20260722")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IDate>(json, "en-US"));
    }
}
