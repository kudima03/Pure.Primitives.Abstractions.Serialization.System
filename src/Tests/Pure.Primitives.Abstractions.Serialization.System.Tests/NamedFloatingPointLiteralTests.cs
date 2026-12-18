using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Double = Primitives.Number.Double;

public sealed record NamedFloatingPointLiteralTests
{
    [Theory]
    [InlineData(double.NaN, "\"NaN\"")]
    [InlineData(double.PositiveInfinity, "\"Infinity\"")]
    [InlineData(double.NegativeInfinity, "\"-Infinity\"")]
    [InlineData(1.5, "1.5")]
    public void RoundTripDouble(double value, string expected)
    {
        Json json = new Json(JsonNumberHandling.AllowNamedFloatingPointLiterals);

        Assert.Equal(expected, json.Text<INumber<double>>(new Double(value), "ar-SA"));
        Assert.Equal(value, json.Value<INumber<double>>(expected, "ar-SA").NumberValue);
    }

    [Theory]
    [InlineData(float.NaN, "\"NaN\"")]
    [InlineData(float.PositiveInfinity, "\"Infinity\"")]
    [InlineData(float.NegativeInfinity, "\"-Infinity\"")]
    [InlineData(1.5f, "1.5")]
    public void RoundTripFloat(float value, string expected)
    {
        Json json = new Json(JsonNumberHandling.AllowNamedFloatingPointLiterals);

        Assert.Equal(expected, json.Text<INumber<float>>(new Float(value), "ar-SA"));
        Assert.Equal(value, json.Value<INumber<float>>(expected, "ar-SA").NumberValue);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ThrowArgumentExceptionOnWriteByDefault(double value)
    {
        _ = Assert.Throws<ArgumentException>(() =>
            new Json().Text<INumber<double>>(new Double(value))
        );
        _ = Assert.Throws<ArgumentException>(() =>
            new Json().Text<INumber<float>>(new Float((float)value))
        );
    }

    [Theory]
    [InlineData("\"NaN\"")]
    [InlineData("\"Infinity\"")]
    [InlineData("\"-Infinity\"")]
    public void ThrowJsonExceptionOnReadByDefault(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<INumber<double>>(json));
        _ = Assert.Throws<JsonException>(() => new Json().Value<INumber<float>>(json));
    }

    [Theory]
    [InlineData(double.NaN, "\"NaN\"")]
    [InlineData(double.PositiveInfinity, "\"Infinity\"")]
    [InlineData(double.NegativeInfinity, "\"-Infinity\"")]
    public void WriteWhenNumbersAreWrittenAsStrings(double value, string expected)
    {
        Json json = new Json(JsonNumberHandling.WriteAsString);

        Assert.Equal(expected, json.Text<INumber<double>>(new Double(value)));
        Assert.Equal(expected, json.Text<INumber<float>>(new Float((float)value)));
    }
}
