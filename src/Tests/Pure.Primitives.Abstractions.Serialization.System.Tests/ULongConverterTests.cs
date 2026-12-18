using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record ULongConverterTests : NumberConverterTests<ulong>
{
    protected override IReadOnlyDictionary<string, ulong> Literals =>
        new Dictionary<string, ulong>
        {
            { "0", ulong.MinValue },
            { "42", 42 },
            { "18446744073709551615", ulong.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        [
            "-1",
            "18446744073709551616",
            "1.5",
            "\"-1\"",
            "\"18446744073709551616\"",
            "\"1.5\"",
            "\"NaN\"",
        ];

    protected override INumber<ulong> Number(ulong value)
    {
        return new ULong(value);
    }
}
