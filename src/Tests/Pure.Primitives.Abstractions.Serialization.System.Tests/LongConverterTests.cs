using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record LongConverterTests : NumberConverterTests<long>
{
    protected override IReadOnlyDictionary<string, long> Literals =>
        new Dictionary<string, long>
        {
            { "-9223372036854775808", long.MinValue },
            { "42", 42 },
            { "9223372036854775807", long.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        [
            "-9223372036854775809",
            "9223372036854775808",
            "1.5",
            "\"-9223372036854775809\"",
            "\"9223372036854775808\"",
            "\"1.5\"",
            "\"NaN\"",
        ];

    protected override INumber<long> Number(long value)
    {
        return new Long(value);
    }
}
