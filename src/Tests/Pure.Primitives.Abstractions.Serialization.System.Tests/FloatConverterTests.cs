using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record FloatConverterTests : NumberConverterTests<float>
{
    protected override IReadOnlyDictionary<string, float> Literals =>
        new Dictionary<string, float>
        {
            { "-3.4028235E+38", float.MinValue },
            { "1234.56", 1234.56f },
            { "0.1", 0.1f },
            { "1E-45", float.Epsilon },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        ["\"1E+40\"", "\"1234,56\"", "\"nan\"", "\"+Infinity\""];

    protected override INumber<float> Number(float value)
    {
        return new Float(value);
    }
}
