using System.Globalization;
using System.Text.Json;
using Pure.Primitives.Abstractions.Date;

namespace Pure.Primitives.Abstractions.Serialization.System;

internal sealed record IsoDate
{
    private const string Format = "yyyy-MM-dd";

    private readonly Lazy<DateOnly> _value;

    public IsoDate(IDate date)
        : this(new Lazy<DateOnly>(() => Composed(date))) { }

    public IsoDate(string text)
        : this(new Lazy<DateOnly>(() => Parsed(text))) { }

    private IsoDate(Lazy<DateOnly> value)
    {
        _value = value;
    }

    public DateOnly Value => _value.Value;

    public string Text => Value.ToString(Format, CultureInfo.InvariantCulture);

    private static DateOnly Composed(IDate date)
    {
        return new DateOnly(
            date.Year.NumberValue,
            date.Month.NumberValue,
            date.Day.NumberValue
        );
    }

    private static DateOnly Parsed(string text)
    {
        return DateOnly.TryParseExact(
            text,
            Format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateOnly date
        )
            ? date
            : throw new JsonException();
    }
}
