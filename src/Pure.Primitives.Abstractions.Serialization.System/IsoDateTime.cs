using System.Text.Json;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Time = Primitives.Time.Time;

/// <summary>
/// A UTC instant. Text with an offset is converted to UTC, and text without one is
/// already in UTC.
/// </summary>
internal sealed record IsoDateTime
{
    private readonly Lazy<IDateTime> _value;

    public IsoDateTime(IDateTime dateTime)
        : this(new Lazy<IDateTime>(() => dateTime)) { }

    public IsoDateTime(string text)
        : this(new Lazy<IDateTime>(() => Parsed(text))) { }

    private IsoDateTime(Lazy<IDateTime> value)
    {
        _value = value;
    }

    public IDateTime Value => _value.Value;

    public string Text => $"{new IsoDate(Value).Text}T{new IsoTime(Value).Text}Z";

    private static DateTime Parsed(string text)
    {
        if (text.Split('T') is not [string date, string timeWithOffset])
        {
            throw new JsonException();
        }

        string time = timeWithOffset.Split('Z', '+', '-')[0];

        return Utc(
            new IsoDate(date).Value,
            new IsoTime(time).Value,
            new IsoOffset(timeWithOffset[time.Length..]).Value
        );
    }

    // An offset has whole minutes, so seconds and their fraction stay as they are.
    private static DateTime Utc(DateOnly date, ITime time, TimeSpan offset)
    {
        try
        {
            global::System.DateTime utc =
                date.ToDateTime(
                    new TimeOnly(time.Hour.NumberValue, time.Minute.NumberValue)
                ) - offset;

            return new DateTime(
                new Date(DateOnly.FromDateTime(utc)),
                new Time(
                    new UShort((ushort)utc.Hour),
                    new UShort((ushort)utc.Minute),
                    time.Second,
                    time.Millisecond,
                    time.Microsecond,
                    time.Nanosecond
                )
            );
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new JsonException(null, exception);
        }
    }
}
