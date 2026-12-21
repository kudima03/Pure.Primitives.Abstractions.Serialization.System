using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Decimal = Pure.Primitives.Number.Decimal;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class DecimalConverter : JsonConverter<Number.INumber<decimal>>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(Number.INumber<decimal>).IsAssignableFrom(typeToConvert);
    }

    public override Number.INumber<decimal> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<Number.INumber<decimal>>(
            typeToConvert,
            new Decimal(
                new QuotedNumber<decimal>(options.NumberHandling).Read(
                    ref reader,
                    Utf8Parser.TryParse
                ) ?? reader.GetDecimal()
            )
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<decimal> value,
        JsonSerializerOptions options
    )
    {
        decimal number = value.NumberValue;

        if (!new QuotedNumber<decimal>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
