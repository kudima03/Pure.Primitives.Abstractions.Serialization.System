using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record IntConverterTests : NumberConverterTests<int>
{
    protected override IReadOnlyDictionary<string, int> Literals =>
        new Dictionary<string, int>
        {
            { "-2147483648", int.MinValue },
            { "42", 42 },
            { "2147483647", int.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        [
            "-2147483649",
            "2147483648",
            "1.5",
            "\"-2147483649\"",
            "\"2147483648\"",
            "\"1.5\"",
            "\"NaN\"",
        ];

    protected override INumber<int> Number(int value)
    {
        return new Int(value);
    }
}
