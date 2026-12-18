using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record ShortConverterTests : NumberConverterTests<short>
{
    protected override IReadOnlyDictionary<string, short> Literals =>
        new Dictionary<string, short>
        {
            { "-32768", short.MinValue },
            { "42", 42 },
            { "32767", short.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        ["-32769", "32768", "1.5", "\"-32769\"", "\"32768\"", "\"1.5\"", "\"NaN\""];

    protected override INumber<short> Number(short value)
    {
        return new Short(value);
    }
}
