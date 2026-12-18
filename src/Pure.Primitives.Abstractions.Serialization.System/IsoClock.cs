using System.Globalization;
using System.Text.Json;

namespace Pure.Primitives.Abstractions.Serialization.System;

/// <summary>
/// Hours, minutes and seconds in one of the given formats. <see cref="TimeSpan"/> does
/// the parsing because <see cref="TimeOnly"/> on .NET 11 reads 24:00 as 00:00.
/// </summary>
internal sealed record IsoClock
{
    private readonly Lazy<TimeSpan> _value;

    public IsoClock(string text, params string[] formats)
    {
        _value = new Lazy<TimeSpan>(() =>
            TimeSpan.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                out TimeSpan clock
            )
                ? clock
                : throw new JsonException()
        );
    }

    public TimeSpan Value => _value.Value;
}
