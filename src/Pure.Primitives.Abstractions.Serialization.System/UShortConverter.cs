using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class UShortConverter : JsonConverter<Number.INumber<ushort>>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(Number.INumber<ushort>).IsAssignableFrom(typeToConvert);
    }

    public override Number.INumber<ushort> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<Number.INumber<ushort>>(
            typeToConvert,
            new UShort(
                new QuotedNumber<ushort>(options.NumberHandling).Read(
                    ref reader,
                    Utf8Parser.TryParse
                ) ?? reader.GetUInt16()
            )
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<ushort> value,
        JsonSerializerOptions options
    )
    {
        ushort number = value.NumberValue;

        if (!new QuotedNumber<ushort>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
