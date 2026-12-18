using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Double = Primitives.Number.Double;

public sealed record DoubleConverterTests : NumberConverterTests<double>
{
    protected override IReadOnlyDictionary<string, double> Literals =>
        new Dictionary<string, double>
        {
            { "-1.7976931348623157E+308", double.MinValue },
            { "1234.56", 1234.56 },
            { "0.1", 0.1 },
            { "5E-324", double.Epsilon },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        ["\"1E+400\"", "\"1234,56\"", "\"nan\"", "\"+Infinity\""];

    protected override INumber<double> Number(double value)
    {
        return new Double(value);
    }
}
