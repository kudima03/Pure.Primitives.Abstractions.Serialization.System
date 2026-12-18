using System.Globalization;
using System.Text.Json;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

using Time = Primitives.Time.Time;

internal sealed record IsoTime
{
    private const string Full = @"hh\:mm\:ss";

    private const string WithoutSeconds = @"hh\:mm";

    private readonly Lazy<ITime> _value;

    public IsoTime(ITime time)
        : this(new Lazy<ITime>(() => Validated(time))) { }

    public IsoTime(string text)
        : this(new Lazy<ITime>(() => Parsed(text))) { }

    private IsoTime(Lazy<ITime> value)
    {
        _value = value;
    }

    public ITime Value => _value.Value;

    public string Text =>
        string.Create(
                CultureInfo.InvariantCulture,
                $"{Value.Hour.NumberValue:D2}:{Value.Minute.NumberValue:D2}:{Value.Second.NumberValue:D2}.{Value.Millisecond.NumberValue:D3}{Value.Microsecond.NumberValue:D3}{Value.Nanosecond.NumberValue:D3}"
            )
            .TrimEnd('0')
            .TrimEnd('.');

    private static Time Validated(ITime time)
    {
        return new Time(
            time.Hour,
            time.Minute,
            time.Second,
            time.Millisecond,
            time.Microsecond,
            time.Nanosecond
        );
    }

    private static Time Parsed(string text)
    {
        return text.Split('.') switch
        {
            [string clock] => Composed(new IsoClock(clock, Full, WithoutSeconds), 0),
            [string clock, { Length: > 0 and <= 9 } fraction]
                when fraction.All(char.IsAsciiDigit) => Composed(
                new IsoClock(clock, Full),
                int.Parse(fraction.PadRight(9, '0'), CultureInfo.InvariantCulture)
            ),
            _ => throw new JsonException(),
        };
    }

    private static Time Composed(IsoClock clock, int nanoseconds)
    {
        return new Time(
            new UShort((ushort)clock.Value.Hours),
            new UShort((ushort)clock.Value.Minutes),
            new UShort((ushort)clock.Value.Seconds),
            new UShort((ushort)(nanoseconds / 1_000_000)),
            new UShort((ushort)(nanoseconds / 1_000 % 1_000)),
            new UShort((ushort)(nanoseconds % 1_000))
        );
    }
}
