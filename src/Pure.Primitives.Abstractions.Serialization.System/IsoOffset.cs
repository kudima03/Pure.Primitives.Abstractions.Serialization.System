using System.Text.Json;

namespace Pure.Primitives.Abstractions.Serialization.System;

internal sealed record IsoOffset
{
    private const string Full = @"hh\:mm";

    private const string WithoutMinutes = "hh";

    private readonly Lazy<TimeSpan> _value;

    public IsoOffset(string text)
    {
        _value = new Lazy<TimeSpan>(() =>
            text switch
            {
                "" or "Z" or "z" => TimeSpan.Zero,
                ['+', .. string ahead] => new IsoClock(ahead, Full, WithoutMinutes).Value,
                ['-', .. string behind] => -new IsoClock(
                    behind,
                    Full,
                    WithoutMinutes
                ).Value,
                _ => throw new JsonException(),
            }
        );
    }

    public TimeSpan Value => _value.Value;
}
