using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record UShortConverterTests : NumberConverterTests<ushort>
{
    protected override IReadOnlyDictionary<string, ushort> Literals =>
        new Dictionary<string, ushort>
        {
            { "0", ushort.MinValue },
            { "42", 42 },
            { "65535", ushort.MaxValue },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        ["-1", "65536", "1.5", "\"-1\"", "\"65536\"", "\"1.5\"", "\"NaN\""];

    protected override INumber<ushort> Number(ushort value)
    {
        return new UShort(value);
    }
}
