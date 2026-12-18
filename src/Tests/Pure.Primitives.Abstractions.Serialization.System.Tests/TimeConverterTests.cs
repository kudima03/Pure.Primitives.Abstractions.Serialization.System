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
            "\"09:05:07.001002003\"",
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
            new Json().Value<ITime>("\"21:05:07.001002003\"", culture),
            21,
            5,
            7,
            1,
            2,
            3
        );
    }

    [Theory]
    [InlineData(0, 0, 0, "\"10:20:30\"")]
    [InlineData(500, 0, 0, "\"10:20:30.5\"")]
    [InlineData(0, 10, 0, "\"10:20:30.00001\"")]
    [InlineData(0, 0, 1, "\"10:20:30.000000001\"")]
    [InlineData(999, 999, 999, "\"10:20:30.999999999\"")]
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

    [Fact]
    public void WriteMidnightWithAllZeros()
    {
        Assert.Equal(
            "\"00:00:00\"",
            new Json().Text<ITime>(CreateTime(0, 0, 0, 0, 0, 0))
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

    [Fact]
    public void ReadWithoutSeconds()
    {
        AssertTime(new Json().Value<ITime>("\"10:20\""), 10, 20, 0, 0, 0, 0);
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
    [InlineData("\"10:20:30Z\"")]
    [InlineData("\"10:20:30+03:00\"")]
    [InlineData("\"10:20:30-05:00\"")]
    [InlineData("\"10:20:30.5Z\"")]
    [InlineData("\"2026-07-22T10:20:30\"")]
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
