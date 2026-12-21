using System.Text.Json;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Time = Primitives.Time.Time;

public sealed record TimeConverterTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void WriteInAnyCulture(string culture)
    {
        Assert.Equal(
            "\"09:05:07.001002003Z\"",
            new Json().Text<ITime>(CreateTime(9, 5, 7, 1, 2, 3), culture)
        );
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    public void ReadInAnyCulture(string culture)
    {
        AssertTime(
            new Json().Value<ITime>("\"21:05:07.001002003Z\"", culture),
            21,
            5,
            7,
            1,
            2,
            3
        );
    }

    [Theory]
    [InlineData("en-US", "UTC")]
    [InlineData("de-DE", "Asia/Kathmandu")]
    [InlineData("ar-SA", "America/St_Johns")]
    public void RoundTripInAnyCultureAndTimeZone(string culture, string timeZone)
    {
        string json = new Json().Text<ITime>(
            CreateTime(23, 30, 15, 1, 2, 3),
            culture,
            timeZone
        );

        Assert.Equal("\"23:30:15.001002003Z\"", json);
        AssertTime(new Json().Value<ITime>(json, culture, timeZone), 23, 30, 15, 1, 2, 3);
    }

    [Theory]
    [InlineData(0, 0, 0, "\"10:20:30Z\"")]
    [InlineData(500, 0, 0, "\"10:20:30.5Z\"")]
    [InlineData(0, 10, 0, "\"10:20:30.00001Z\"")]
    [InlineData(0, 0, 1, "\"10:20:30.000000001Z\"")]
    [InlineData(999, 999, 999, "\"10:20:30.999999999Z\"")]
    public void WriteFractionWithoutTrailingZeros(
        ushort millisecond,
        ushort microsecond,
        ushort nanosecond,
        string expected
    )
    {
        Assert.Equal(
            expected,
            new Json().Text<ITime>(
                CreateTime(10, 20, 30, millisecond, microsecond, nanosecond)
            )
        );
    }

    [Theory]
    [InlineData(0, "\"00:00:00Z\"")]
    [InlineData(1, "\"00:00:00.000000001Z\"")]
    public void WriteMidnight(ushort nanosecond, string expected)
    {
        Assert.Equal(
            expected,
            new Json().Text<ITime>(CreateTime(0, 0, 0, 0, 0, nanosecond))
        );
    }

    [Theory]
    [InlineData("\"10:20:30.1\"", 100, 0, 0)]
    [InlineData("\"10:20:30.1234567\"", 123, 456, 700)]
    [InlineData("\"10:20:30.123456789\"", 123, 456, 789)]
    [InlineData("\"10:20:30.000000000\"", 0, 0, 0)]
    public void ReadFraction(
        string json,
        ushort millisecond,
        ushort microsecond,
        ushort nanosecond
    )
    {
        AssertTime(
            new Json().Value<ITime>(json),
            10,
            20,
            30,
            millisecond,
            microsecond,
            nanosecond
        );
    }

    [Theory]
    [InlineData("10:20")]
    [InlineData("10:20Z")]
    [InlineData("10:20z")]
    public void ReadWithoutSeconds(string text)
    {
        AssertTime(new Json().Value<ITime>($"\"{text}\""), 10, 20, 0, 0, 0, 0);
    }

    [Theory]
    [InlineData("10:20:30Z", "10:20:30Z")]
    [InlineData("10:20:30z", "10:20:30Z")]
    [InlineData("10:20:30.5Z", "10:20:30.5Z")]
    [InlineData("10:20:30.5z", "10:20:30.5Z")]
    [InlineData("00:00:00.000000001Z", "00:00:00.000000001Z")]
    public void ReadUtc(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("10:20:30", "10:20:30Z")]
    [InlineData("10:20:30.5", "10:20:30.5Z")]
    [InlineData("10:20", "10:20:00Z")]
    [InlineData("00:00:00", "00:00:00Z")]
    public void ReadWithoutOffsetAsUtc(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("10:00:00+03:00", "07:00:00Z")]
    [InlineData("10:00+03:00", "07:00:00Z")]
    [InlineData("10:00:00+03", "07:00:00Z")]
    [InlineData("10:00:00-05:00", "15:00:00Z")]
    [InlineData("10:00-05:00", "15:00:00Z")]
    [InlineData("10:00:00-05", "15:00:00Z")]
    [InlineData("10:00:00+05:45", "04:15:00Z")]
    [InlineData("10:00:00-03:30", "13:30:00Z")]
    [InlineData("10:00:00+00:00", "10:00:00Z")]
    [InlineData("10:00:00-00:00", "10:00:00Z")]
    [InlineData("10:20:30.123456789+03:00", "07:20:30.123456789Z")]
    public void ReadOffsetAsUtc(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Theory]
    [InlineData("01:30+03:00", "22:30:00Z")]
    [InlineData("00:00+00:01", "23:59:00Z")]
    [InlineData("00:00:00.000000001+00:01", "23:59:00.000000001Z")]
    [InlineData("12:00+23:59", "12:01:00Z")]
    [InlineData("01:02:03.123456789+03:00", "22:02:03.123456789Z")]
    [InlineData("23:00-02:00", "01:00:00Z")]
    [InlineData("23:59-00:01", "00:00:00Z")]
    [InlineData("23:59:59.999999999-00:01", "00:00:59.999999999Z")]
    [InlineData("12:00-23:59", "11:59:00Z")]
    [InlineData("22:02:03.123456789-03:00", "01:02:03.123456789Z")]
    public void ReadOffsetPastMidnightAsUtc(string text, string expected)
    {
        Assert.Equal($"\"{expected}\"", RoundTrip(text));
    }

    [Fact]
    public void RoundTripEveryNanosecond()
    {
        Assert.All(Enumerable.Range(0, 1000), nanosecond =>
        {
            string json = new Json().Text<ITime>(
                CreateTime(23, 59, 59, 999, 999, (ushort)nanosecond)
            );

            Assert.Equal(
                nanosecond,
                new Json().Value<ITime>(json).Nanosecond.NumberValue
            );
        });
    }

    [Theory]
    [InlineData("\"10:20:30.1234567890\"")]
    [InlineData("\"10:20:30.\"")]
    [InlineData("\"10:20:30.5.5\"")]
    [InlineData("\"10:20:30.-5\"")]
    [InlineData("\"10:20:30.12345678\\u0000\"")]
    [InlineData("\"10:20:30,5\"")]
    [InlineData("\"10:20.5\"")]
    [InlineData("\"10:20.5Z\"")]
    [InlineData("\"10:20:30.Z\"")]
    [InlineData("\"10:20:30.1234567890Z\"")]
    [InlineData("\"10:20:30ZZ\"")]
    [InlineData("\"10:20:30zz\"")]
    [InlineData("\"10:20:30Zz\"")]
    [InlineData("\"10:20:30Z+03:00\"")]
    [InlineData("\"10:20:30+03:00Z\"")]
    [InlineData("\"10:20:30 Z\"")]
    [InlineData("\"10:20:30Z \"")]
    [InlineData("\"10:20:30UTC\"")]
    [InlineData("\"10:20:30+\"")]
    [InlineData("\"10:20:30-\"")]
    [InlineData("\"10:20:30+0300\"")]
    [InlineData("\"10:20:30+3:00\"")]
    [InlineData("\"10:20:30+3\"")]
    [InlineData("\"10:20:30+24:00\"")]
    [InlineData("\"10:20:30-24:00\"")]
    [InlineData("\"10:20:30+03:60\"")]
    [InlineData("\"10:20:30+03:00:00\"")]
    [InlineData("\"10:20:30+-03:00\"")]
    [InlineData("\"10:20:30--03:00\"")]
    [InlineData("\"10:20:30+03:00+03:00\"")]
    [InlineData("\"10:20:30+03:00 \"")]
    [InlineData("\"Z\"")]
    [InlineData("\"+03:00\"")]
    [InlineData("\"24:00Z\"")]
    [InlineData("\"24:00+03:00\"")]
    [InlineData("\"10:20:60Z\"")]
    [InlineData("\"2026-07-22T10:20:30\"")]
    [InlineData("\"2026-07-22T10:20:30Z\"")]
    [InlineData("\"24:00\"")]
    [InlineData("\"24:00:00\"")]
    [InlineData("\"10:60:00\"")]
    [InlineData("\"10:20:60\"")]
    [InlineData("\"-10:20:30\"")]
    [InlineData("\"1:20:30\"")]
    [InlineData("\"10\"")]
    [InlineData("\"10:20 PM\"")]
    [InlineData("\" 10:20:30\"")]
    [InlineData("\"10:20:30\\u0000\"")]
    [InlineData("\"\"")]
    [InlineData("10")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<ITime>(json, "en-US"));
    }

    [Fact]
    public void ThrowArgumentExceptionOnWriteOfInvalidTime()
    {
        _ = Assert.Throws<ArgumentException>(() =>
            new Json().Text<ITime>(new UncheckedTime())
        );
    }

    private static string RoundTrip(string text)
    {
        return new Json().Text(new Json().Value<ITime>($"\"{text}\""));
    }

    private static Time CreateTime(
        ushort hour,
        ushort minute,
        ushort second,
        ushort millisecond,
        ushort microsecond,
        ushort nanosecond
    )
    {
        return new Time(
            new UShort(hour),
            new UShort(minute),
            new UShort(second),
            new UShort(millisecond),
            new UShort(microsecond),
            new UShort(nanosecond)
        );
    }

    private static void AssertTime(
        ITime time,
        ushort hour,
        ushort minute,
        ushort second,
        ushort millisecond,
        ushort microsecond,
        ushort nanosecond
    )
    {
        Assert.Equal(hour, time.Hour.NumberValue);
        Assert.Equal(minute, time.Minute.NumberValue);
        Assert.Equal(second, time.Second.NumberValue);
        Assert.Equal(millisecond, time.Millisecond.NumberValue);
        Assert.Equal(microsecond, time.Microsecond.NumberValue);
        Assert.Equal(nanosecond, time.Nanosecond.NumberValue);
    }

    private sealed record UncheckedTime : ITime
    {
        public INumber<ushort> Hour => new Zero<ushort>();

        public INumber<ushort> Minute => new Zero<ushort>();

        public INumber<ushort> Second => new Zero<ushort>();

        public INumber<ushort> Millisecond => new Zero<ushort>();

        public INumber<ushort> Microsecond => new Zero<ushort>();

        public INumber<ushort> Nanosecond => new UShort(1000);
    }
}
