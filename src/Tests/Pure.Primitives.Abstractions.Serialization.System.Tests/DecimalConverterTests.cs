using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Decimal = Primitives.Number.Decimal;

public sealed record DecimalConverterTests : NumberConverterTests<decimal>
{
    protected override IReadOnlyDictionary<string, decimal> Literals =>
        new Dictionary<string, decimal>
        {
            { "-79228162514264337593543950335", decimal.MinValue },
            { "1234.5600", 1234.5600m },
            { "0.0000000000000000000000000001", 0.0000000000000000000000000001m },
        };

    protected override IEnumerable<string> InvalidLiterals =>
        [
            "79228162514264337593543950336",
            "\"79228162514264337593543950336\"",
            "\"1234,56\"",
            "\"NaN\"",
        ];

    protected override INumber<decimal> Number(decimal value)
    {
        return new Decimal(value);
    }
}
