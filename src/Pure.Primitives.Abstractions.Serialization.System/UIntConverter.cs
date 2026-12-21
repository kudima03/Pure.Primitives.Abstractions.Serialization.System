using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class UIntConverter : JsonConverter<Number.INumber<uint>>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(Number.INumber<uint>).IsAssignableFrom(typeToConvert);
    }

    public override Number.INumber<uint> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<Number.INumber<uint>>(
            typeToConvert,
            new UInt(
                new QuotedNumber<uint>(options.NumberHandling).Read(
                    ref reader,
                    Utf8Parser.TryParse
                ) ?? reader.GetUInt32()
            )
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<uint> value,
        JsonSerializerOptions options
    )
    {
        uint number = value.NumberValue;

        if (!new QuotedNumber<uint>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
