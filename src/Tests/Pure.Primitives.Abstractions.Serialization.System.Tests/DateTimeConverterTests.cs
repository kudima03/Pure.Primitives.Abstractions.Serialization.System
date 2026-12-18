using System.Text.Json;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Time = Primitives.Time.Time;

public sealed record DateTimeConverterTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void WriteInAnyCulture(string culture)
    {
        IDateTime dateTime = new DateTime(
            new Date(new DateOnly(2026, 7, 2)),
            new Time(
                new UShort(21),
                new UShort(5),
                new UShort(7),
                new UShort(1),
                new UShort(2),
                new UShort(3)
            )
        );

        Assert.Equal(
            "\"2026-07-02T21:05:07.001002003Z\"",
            new Json().Text(dateTime, culture)
        );
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void ReadInAnyCulture(string culture)
    {
        IDateTime dateTime = new Json().Value<IDateTime>(
            "\"2026-07-02T21:05:07.001002003Z\"",
            culture
        );

        Assert.Equal(2026, dateTime.Year.NumberValue);
        Assert.Equal(7, dateTime.Month.NumberValue);
        Assert.Equal(2, dateTime.Day.NumberValue);
        Assert.Equal(21, dateTime.Hour.NumberValue);
        Assert.Equal(5, dateTime.Minute.NumberValue);
        Assert.Equal(7, dateTime.Second.NumberValue);
        Assert.Equal(1, dateTime.Millisecond.NumberValue);
        Assert.Equal(2, dateTime.Microsecond.NumberValue);
        Assert.Equal(3, dateTime.Nanosecond.NumberValue);
    }

    [Theory]
    [InlineData("2026-07-22T10:00:00Z", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T10:00:00", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T10:00", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T10:00Z", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T10:00:00+03:00", "2026-07-22T07:00:00Z")]
    [InlineData("2026-07-22T10:00+03:00", "2026-07-22T07:00:00Z")]
    [InlineData("2026-07-22T10:00:00+03", "2026-07-22T07:00:00Z")]
    [InlineData("2026-07-22T10:00:00-05:00", "2026-07-22T15:00:00Z")]
    [InlineData("2026-07-22T10:00:00-05", "2026-07-22T15:00:00Z")]
    [InlineData("2026-07-22T10:00:00+05:45", "2026-07-22T04:15:00Z")]
    [InlineData("2026-07-22T10:00:00-00:00", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T01:00:00+03:00", "2026-07-21T22:00:00Z")]
    [InlineData("2026-07-22T22:00:00-05:00", "2026-07-23T03:00:00Z")]
    [InlineData("2026-01-01T01:00:00+03:00", "2025-12-31T22:00:00Z")]
    [InlineData("2024-02-28T22:00:00-05:00", "2024-02-29T03:00:00Z")]
    public void ReadAsUtc(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("2026-07-22T10:00:00.1Z", "2026-07-22T10:00:00.1Z")]
    [InlineData("2026-07-22T10:00:00.1234567Z", "2026-07-22T10:00:00.1234567Z")]
    [InlineData("2026-07-22T10:00:00.123456789Z", "2026-07-22T10:00:00.123456789Z")]
    [InlineData("2026-07-22T10:00:00.100000000Z", "2026-07-22T10:00:00.1Z")]
    [InlineData("2026-07-22T10:00:00.000", "2026-07-22T10:00:00Z")]
    [InlineData("2026-07-22T01:02:03.123456789+03:00", "2026-07-21T22:02:03.123456789Z")]
    public void KeepFraction(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("0001-01-01T00:00:00", "0001-01-01T00:00:00Z")]
    [InlineData("0001-01-01T03:00:00+03:00", "0001-01-01T00:00:00Z")]
    [InlineData("9999-12-31T23:59:59.999999999Z", "9999-12-31T23:59:59.999999999Z")]
    [InlineData("9999-12-31T18:59:59.999999999-05:00", "9999-12-31T23:59:59.999999999Z")]
    public void ReadLimitsOfRange(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("\"0001-01-01T02:59:59+03:00\"")]
    [InlineData("\"9999-12-31T19:00:00-05:00\"")]
    [InlineData("\"2026-07-22T10:00:00.1234567890Z\"")]
    [InlineData("\"2026-07-22T10:00:00.Z\"")]
    [InlineData("\"2026-07-22\"")]
    [InlineData("\"2026-07-22Z\"")]
    [InlineData("\"2026-07-22T\"")]
    [InlineData("\"2026-07-22T+03:00\"")]
    [InlineData("\"2026-07-22T10:00:00T10:00:00\"")]
    [InlineData("\"2026-07-22 10:00:00\"")]
    [InlineData("\"2026-07-22t10:00:00Z\"")]
    [InlineData("\"2026-07-22T10:00:00z\"")]
    [InlineData("\"2026-07-22T24:00:00Z\"")]
    [InlineData("\"2026-07-22T10:00:60Z\"")]
    [InlineData("\"2026-02-29T10:00:00Z\"")]
    [InlineData("\"2026-07-22T10:00:00ZZ\"")]
    [InlineData("\"2026-07-22T10:00:00Z+03:00\"")]
    [InlineData("\"2026-07-22T10:00:00+\"")]
    [InlineData("\"2026-07-22T10:00:00+0300\"")]
    [InlineData("\"2026-07-22T10:00:00+3:00\"")]
    [InlineData("\"2026-07-22T10:00:00+24:00\"")]
    [InlineData("\"2026-07-22T10:00:00+03:60\"")]
    [InlineData("\"2026-07-22T10:00:00+03:00:00\"")]
    [InlineData("\"2026-07-22T10:00:00+-03:00\"")]
    [InlineData("\"7/22/2026 10:00:00 AM\"")]
    [InlineData("\"\"")]
    [InlineData("1784714400")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() =>
            new Json().Value<IDateTime>(json, "en-US")
        );
    }

    private static string RoundTrip(string text)
    {
        return new Json().Text(new Json().Value<IDateTime>($"\"{text}\""));
    }
}
