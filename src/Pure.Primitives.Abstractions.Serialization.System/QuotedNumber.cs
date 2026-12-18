using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pure.Primitives.Abstractions.Serialization.System;

/// <summary>
/// A number written as a JSON string, as far as <see cref="JsonNumberHandling"/> allows
/// it. The built-in converters cannot do this for us: before .NET 11 they ignore the
/// handling when another converter calls them.
/// </summary>
internal sealed record QuotedNumber<T>
    where T : struct, INumberBase<T>
{
    private readonly JsonNumberHandling _handling;

    public QuotedNumber(JsonNumberHandling handling)
    {
        _handling = handling;
    }

    public delegate bool Parser(
        ReadOnlySpan<byte> source,
        out T value,
        out int bytesConsumed,
        char standardFormat
    );

    /// <summary>Returns null when the token is not an allowed quoted number.</summary>
    public T? Read(ref Utf8JsonReader reader, Parser parser)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            return null;
        }

        string text = reader.GetString()!;
        byte[] source = Encoding.UTF8.GetBytes(text);

        return
            parser(source, out T value, out int bytesConsumed, default)
            && bytesConsumed == source.Length
            && (T.IsFinite(value) || text is "NaN" or "Infinity" or "-Infinity")
            && Allows(JsonNumberHandling.AllowReadingFromString, value)
            ? value
            : null;
    }

    /// <summary>Returns false when the number has to be written without quotes.</summary>
    public bool TryWrite(Utf8JsonWriter writer, T value)
    {
        if (!Allows(JsonNumberHandling.WriteAsString, value))
        {
            return false;
        }

        // The built-in converters do not escape the plus sign of an exponent.
        writer.WriteStringValue(
            JsonEncodedText.Encode(
                value.ToString(null, CultureInfo.InvariantCulture),
                JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            )
        );

        return true;
    }

    private bool Allows(JsonNumberHandling quoted, T value)
    {
        JsonNumberHandling allowed = T.IsFinite(value)
            ? quoted
            : quoted | JsonNumberHandling.AllowNamedFloatingPointLiterals;

        return (_handling & allowed) != 0;
    }
}
