using System.Text.Json;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record DayOfWeekConverterTests
{
    public static TheoryData<IDayOfWeek, string> Days =>
        new TheoryData<IDayOfWeek, string>
        {
            { new Monday(), "\"Monday\"" },
            { new Tuesday(), "\"Tuesday\"" },
            { new Wednesday(), "\"Wednesday\"" },
            { new Thursday(), "\"Thursday\"" },
            { new Friday(), "\"Friday\"" },
            { new Saturday(), "\"Saturday\"" },
            { new Sunday(), "\"Sunday\"" },
        };

    [Theory]
    [MemberData(nameof(Days), DisableDiscoveryEnumeration = true)]
    public void Write(IDayOfWeek day, string json)
    {
        Assert.Equal(json, new Json().Text(day, "de-DE"));
    }

    [Theory]
    [MemberData(nameof(Days), DisableDiscoveryEnumeration = true)]
    public void Read(IDayOfWeek day, string json)
    {
        Assert.Equal(
            day.DayNumberValue.NumberValue,
            new Json().Value<IDayOfWeek>(json, "de-DE").DayNumberValue.NumberValue
        );
    }

    [Theory]
    [InlineData("1")]
    [InlineData("\"1\"")]
    [InlineData("\"monday\"")]
    [InlineData("\"Montag\"")]
    [InlineData("\"\"")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IDayOfWeek>(json));
    }

    [Fact]
    public void ExplainUnknownValue()
    {
        JsonException exception = Assert.Throws<JsonException>(() =>
            new Json().Value<IDayOfWeek>("\"Montag\"")
        );

        Assert.Equal("Unknown value", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void ThrowJsonExceptionOnWriteOfUnknownDay(ushort number)
    {
        _ = Assert.Throws<JsonException>(() =>
            new Json().Text<IDayOfWeek>(new UnknownDay(number))
        );
    }

    private sealed record UnknownDay : IDayOfWeek
    {
        public UnknownDay(ushort number)
        {
            DayNumberValue = new UShort(number);
        }

        public INumber<ushort> DayNumberValue { get; }
    }
}
