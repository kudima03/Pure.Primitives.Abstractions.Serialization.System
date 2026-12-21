namespace Pure.Primitives.Abstractions.Serialization.System;

/// <summary>
/// A value read by a converter, as the type the caller asked for. The converter creates
/// its own implementation of the interface, so another implementation cannot be read.
/// </summary>
internal sealed record RequestedValue<T>
    where T : notnull
{
    private readonly Func<T> _value;

    public RequestedValue(Type type, T value)
    {
        _value = () =>
            type.IsInstanceOfType(value)
                ? value
                : throw new NotSupportedException(
                    $"Cannot read {type}: the converter creates {value.GetType()}."
                );
    }

    public T Value => _value();
}
