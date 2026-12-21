using System.Collections;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Bool;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Char = Primitives.Char.Char;
using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Decimal = Primitives.Number.Decimal;
using Double = Primitives.Number.Double;
using Guid = Primitives.Guid.Guid;
using String = Primitives.String.String;
using Time = Primitives.Time.Time;

internal sealed record DeclaredTypeDto(
    IBool Flag,
    INumber<int> Count,
    IString Name,
    IString? Missing,
    IDateTime At,
    IReadOnlyList<IDayOfWeek> Days
);

/// <summary>
/// Values written and read as their declared Pure interface, one line per value and
/// option set. The golden file holds the lines of the released package.
/// </summary>
internal sealed record DeclaredTypeJson : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator()
    {
        foreach ((string name, JsonSerializerOptions options) in Options())
        {
            foreach (
                (string sample, Func<JsonSerializerOptions, string> text) in Samples()
            )
            {
                yield return $"{name} {sample} {Attempt(() => text(options))}";
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private static string Attempt(Func<string> text)
    {
        try
        {
            return text().Replace("\r", "\\r").Replace("\n", "\\n");
        }
        catch (Exception exception)
        {
            return $"throws {exception.GetType().Name}";
        }
    }

    private static IEnumerable<(string, JsonSerializerOptions)> Options()
    {
        const JsonNumberHandling all =
            JsonNumberHandling.AllowReadingFromString
            | JsonNumberHandling.WriteAsString
            | JsonNumberHandling.AllowNamedFloatingPointLiterals;

        yield return ("default", WithConverters(new JsonSerializerOptions()));
        yield return (
            "web",
            WithConverters(new JsonSerializerOptions(JsonSerializerDefaults.Web))
        );
        yield return (
            "indented",
            WithConverters(new JsonSerializerOptions { WriteIndented = true })
        );
        yield return (
            "relaxed",
            WithConverters(
                new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                }
            )
        );
        yield return (
            "snake-ignore-null",
            WithConverters(
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                }
            )
        );
        yield return (
            "as-string",
            WithConverters(
                new JsonSerializerOptions
                {
                    NumberHandling = JsonNumberHandling.WriteAsString,
                }
            )
        );
        yield return (
            "all-number-handling",
            WithConverters(new JsonSerializerOptions { NumberHandling = all })
        );
    }

    private static JsonSerializerOptions WithConverters(JsonSerializerOptions options)
    {
        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            options.Converters.Add(converter);
        }

        return options;
    }

    private static IEnumerable<(string, Func<JsonSerializerOptions, string>)> Samples()
    {
        yield return Sample<IBool>("true", new True());
        yield return Sample<IBool>("false", new False());
        yield return Sample<IChar>("char", new Char('a'));
        yield return Sample<IChar>("char-quote", new Char('"'));
        yield return Sample<IChar>("char-cyrillic", new Char('ж'));
        yield return Sample<IString>("string", new String("text"));
        yield return Sample<IString>(
            "string-escaped",
            new String("<a href=\"x\">&é😀\n")
        );
        yield return Sample<INumber<int>>("int", new Int(-42));
        yield return Sample<INumber<long>>("long", new Long(long.MaxValue));
        yield return Sample<INumber<short>>("short", new Short(short.MinValue));
        yield return Sample<INumber<uint>>("uint", new UInt(uint.MaxValue));
        yield return Sample<INumber<ulong>>("ulong", new ULong(ulong.MaxValue));
        yield return Sample<INumber<ushort>>("ushort", new UShort(7));
        yield return Sample<INumber<float>>("float", new Float(1.5e30f));
        yield return Sample<INumber<float>>("float-nan", new Float(float.NaN));
        yield return Sample<INumber<double>>("double", new Double(0.1));
        yield return Sample<INumber<double>>(
            "double-infinity",
            new Double(double.NegativeInfinity)
        );
        yield return Sample<INumber<decimal>>("decimal", new Decimal(1.10m));
        yield return Sample<IGuid>(
            "guid",
            new Guid(global::System.Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e"))
        );
        yield return Sample<IDate>("date", new Date(new DateOnly(2026, 7, 2)));
        yield return Sample<ITime>("time", Clock(21, 5, 7, 1, 2, 3));
        yield return Sample<ITime>("time-whole", Clock(0, 0, 0, 0, 0, 0));
        yield return Sample<IDateTime>(
            "date-time",
            new DateTime(new Date(new DateOnly(2026, 7, 2)), Clock(21, 5, 7, 1, 0, 0))
        );
        yield return Sample<IDayOfWeek>("monday", new Monday());
        yield return Sample<IDayOfWeek>("sunday", new Sunday());
        yield return Sample<IReadOnlyList<INumber<int>>>(
            "list",
            [new Int(1), new Int(2)]
        );
        yield return Sample<IReadOnlyDictionary<string, IBool>>(
            "dictionary",
            new Dictionary<string, IBool> { ["Key"] = new True() }
        );
        yield return Sample(
            "dto",
            new DeclaredTypeDto(
                new False(),
                new Int(3),
                new String("name"),
                null,
                new DateTime(new Date(new DateOnly(2026, 1, 1)), Clock(0, 0, 0, 0, 0, 0)),
                [new Tuesday(), new Saturday()]
            )
        );
    }

    private static (string, Func<JsonSerializerOptions, string>) Sample<T>(
        string name,
        T value
    )
    {
        return (name, options => WrittenAndReadAgain(value, options));
    }

    private static string WrittenAndReadAgain<T>(T value, JsonSerializerOptions options)
    {
        string json = JsonSerializer.Serialize(value, options);

        string again = Attempt(() =>
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<T>(json, options),
                options
            )
        );

        return $"{json} {again}";
    }

    private static Time Clock(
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
}
