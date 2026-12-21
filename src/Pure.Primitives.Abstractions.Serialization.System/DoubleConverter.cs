using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Double = Pure.Primitives.Number.Double;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class DoubleConverter : JsonConverter<Number.INumber<double>>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(Number.INumber<double>).IsAssignableFrom(typeToConvert);
    }

    public override Number.INumber<double> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<Number.INumber<double>>(
            typeToConvert,
            new Double(
                new QuotedNumber<double>(options.NumberHandling).Read(
                    ref reader,
                    Utf8Parser.TryParse
                ) ?? reader.GetDouble()
            )
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<double> value,
        JsonSerializerOptions options
    )
    {
        double number = value.NumberValue;

        if (!new QuotedNumber<double>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
