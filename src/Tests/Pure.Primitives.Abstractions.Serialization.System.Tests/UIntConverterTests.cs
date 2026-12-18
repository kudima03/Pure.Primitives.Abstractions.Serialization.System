using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record UIntConverterTests : NumberConverterTests<uint>
{
    protected override IReadOnlyDictionary<string, uint> Literals =>
        new Dictionary<string, uint>
        {
            { "0", uint.MinValue },
            { "42", 42 },
            { "4294967295", uint.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        ["-1", "4294967296", "1.5", "\"-1\"", "\"4294967296\"", "\"1.5\"", "\"NaN\""];

    protected override INumber<uint> Number(uint value)
    {
        return new UInt(value);
    }
}
