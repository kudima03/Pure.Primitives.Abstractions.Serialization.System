using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

using Time = Primitives.Time.Time;

/// <summary>
/// A UTC time of day, written with <c>Z</c> like RFC 3339 full-time. Text with an
/// offset is converted to UTC around midnight, and text without one is already in UTC.
/// </summary>
internal sealed record IsoUtcTime
{
    private readonly Lazy<ITime> _value;

    public IsoUtcTime(ITime time)
        : this(new Lazy<ITime>(() => time)) { }

    public IsoUtcTime(string text)
        : this(new Lazy<ITime>(() => Parsed(text))) { }

    private IsoUtcTime(Lazy<ITime> value)
    {
        _value = value;
    }

    public ITime Value => _value.Value;

    public string Text => $"{new IsoTime(Value).Text}Z";

    private static Time Parsed(string text)
    {
        string time = text.Split('Z', 'z', '+', '-')[0];

        return Utc(new IsoTime(time).Value, new IsoOffset(text[time.Length..]).Value);
    }

    // An offset has whole minutes, so seconds and their fraction stay as they are.
    private static Time Utc(ITime time, TimeSpan offset)
    {
        TimeOnly clock = new TimeOnly(time.Hour.NumberValue, time.Minute.NumberValue);
        TimeOnly utc = clock.Add(-offset);

        return new Time(
            new UShort((ushort)utc.Hour),
            new UShort((ushort)utc.Minute),
            time.Second,
            time.Millisecond,
            time.Microsecond,
            time.Nanosecond
        );
    }
}
