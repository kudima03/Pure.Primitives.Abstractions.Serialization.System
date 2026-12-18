using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public abstract record NumberConverterTests<T>
    where T : struct, global::System.Numerics.INumber<T>
{
    private const JsonNumberHandling All =
        JsonNumberHandling.AllowReadingFromString
        | JsonNumberHandling.WriteAsString
        | JsonNumberHandling.AllowNamedFloatingPointLiterals;

    protected abstract IReadOnlyDictionary<string, T> Literals { get; }

    protected abstract IEnumerable<string> InvalidLiterals { get; }

    protected abstract INumber<T> Number(T value);

    [Fact]
    public void Write()
    {
        Assert.All(Literals, x =>
            Assert.Equal(x.Key, new Json().Text(Number(x.Value), "de-DE"))
        );
    }

    [Fact]
    public void Read()
    {
        Assert.All(Literals, x =>
            Assert.Equal(
                x.Value,
                new Json().Value<INumber<T>>(x.Key, "de-DE").NumberValue
            )
        );
    }

    [Fact]
    public void WriteAsString()
    {
        Assert.All(Literals, x =>
            Assert.Equal(
                $"\"{x.Key}\"",
                new Json(JsonNumberHandling.WriteAsString).Text(Number(x.Value), "de-DE")
            )
        );
    }

    [Fact]
    public void ReadFromString()
    {
        Assert.All(Literals, x =>
            Assert.Equal(
                x.Value,
                new Json(JsonNumberHandling.AllowReadingFromString)
                    .Value<INumber<T>>($"\"{x.Key}\"", "de-DE")
                    .NumberValue
            )
        );
    }

    [Theory]
    [InlineData(JsonNumberHandling.Strict)]
    [InlineData(JsonNumberHandling.WriteAsString)]
    [InlineData(JsonNumberHandling.AllowNamedFloatingPointLiterals)]
    public void ThrowJsonExceptionOnStringWhenNotAllowed(JsonNumberHandling handling)
    {
        Assert.All(Literals.Keys, x =>
            Assert.Throws<JsonException>(() =>
                new Json(handling).Value<INumber<T>>($"\"{x}\"")
            )
        );
    }

    [Fact]
    public void ThrowJsonExceptionOnInvalidValue()
    {
        Assert.All(InvalidLiterals.Concat(["true", "{}", "\"\"", "\"abc\""]), x =>
            Assert.Throws<JsonException>(() => new Json(All).Value<INumber<T>>(x))
        );
    }

    [Fact]
    public void WriteSameTextAsBuiltInConverter()
    {
        Assert.All(Handlings(), handling =>
            Assert.All(Literals.Values, x =>
                Assert.Equal(
                    new Json(handling).Text(x),
                    new Json(handling).Text(Number(x))
                )
            )
        );
    }

    [Theory]
    [InlineData("5")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("1e2")]
    [InlineData("99999999999999999999")]
    [InlineData("\"5\"")]
    [InlineData("\"\\u0035\"")]
    [InlineData("\"+5\"")]
    [InlineData("\"-5\"")]
    [InlineData("\"-0\"")]
    [InlineData("\"007\"")]
    [InlineData("\".5\"")]
    [InlineData("\"5.\"")]
    [InlineData("\"1.5\"")]
    [InlineData("\"1,5\"")]
    [InlineData("\"1e2\"")]
    [InlineData("\"1E+400\"")]
    [InlineData("\"99999999999999999999\"")]
    [InlineData("\" 5\"")]
    [InlineData("\"5 \"")]
    [InlineData("\"5\\u0000\"")]
    [InlineData("\"0x5\"")]
    [InlineData("\"NaN\"")]
    [InlineData("\"Infinity\"")]
    [InlineData("\"-Infinity\"")]
    [InlineData("\"nan\"")]
    [InlineData("\"infinity\"")]
    [InlineData("\"+Infinity\"")]
    public void ReadSameValueAsBuiltInConverter(string json)
    {
        Assert.All(Handlings(), handling =>
            Assert.Equal(
                Result(() => new Json(handling).Value<T>(json)),
                Result(() => new Json(handling).Value<INumber<T>>(json).NumberValue)
            )
        );
    }

    private static IEnumerable<JsonNumberHandling> Handlings()
    {
        return Enumerable.Range(0, (int)All + 1).Select(x => (JsonNumberHandling)x);
    }

    private static string Result(Func<T> read)
    {
        try
        {
            return read().ToString(null, CultureInfo.InvariantCulture);
        }
        catch (JsonException)
        {
            return nameof(JsonException);
        }
    }
}
